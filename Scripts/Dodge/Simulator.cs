#if DEVELOPMENT_BUILD || UNITY_EDITOR
#define LOG_DODGE
#endif// DEVELOPMENT_BUILD || UNITY_EDITOR
using UnityEngine;

using System;
using System.Collections.Generic;

using Random = UnityEngine.Random;
namespace Project.Dodge
{
    public partial class Simulator : MonoBehaviour
    {
        [SerializeField] Player player;
        LinkedList<ICollidable> collidables;

        bool run;
        public bool Run => this.run;

        long timeMs;
        public long TimeMs => this.timeMs;

        int dodgeCount;
        public int DodgeCount
        {
            set => this.dodgeCount = value;
            get => this.dodgeCount;
        }

        int phaseNumber;
        public int PhaseNumber
        {
            set
            {
                this.phaseNumber = Mathf.Clamp(value, 0, this.phaseLast);
                this.phase = this.GetPhaseInfo(this.phaseNumber);
                this.ResetShooters(this.phase?.shoots);
                this.onPhase?.Invoke(this.phaseNumber);
            }
            get => this.phaseNumber;
        }

        int phaseLast;
        public int PhaseLast => this.phaseLast;
        public bool IsPhaseLast() => this.phaseNumber >= this.phaseLast;

        public int PhaseCount => this.balance?.phases?.Count ?? 0;

        [Serializable]
        public struct Shooter
        {
            public int type;
            public long delayMs;
            public bool done;
            public override string ToString() => JsonUtility.ToJson(this);
        }

        List<Shooter> shooters = new();
        public List<Shooter> Shooters => this.shooters;
        public Shooter GetShooter(int index) => -1 < index && index < this.shooters.Count ? this.shooters[index] : default;
        public void ResetShooters(IReadOnlyList<BalanceInfo.ShootInfo> shoots)
        {
            this.shooters.Clear();
            for (int n = 0, nMax = shoots?.Count ?? 0; n < nMax; ++n)
            {
                var shoot = shoots[n];
                this.shooters.Add(new Shooter
                {
                    type = shoot?.type ?? 0,
                    delayMs = shoot?.waitMs ?? 0,
                    done = false,
                });
            }
        }

        [SerializeField] List<BulletInfo> bulletInfos = new();
        public List<BulletInfo> BulletInfos => this.bulletInfos;
        public BulletInfo GetBulletInfo(int type) => -1 < type && type < this.bulletInfos.Count ? this.bulletInfos[type] : default;

        [SerializeField] List<UnityObjectPool<MovableObject>> bulletPools = new();
        public IReadOnlyList<UnityObjectPool<MovableObject>> BulletPools => this.bulletPools;
        public UnityObjectPool<MovableObject> GetBulletPool(int type) => -1 < type && type < this.bulletPools.Count ? this.bulletPools[type] : default;
        public UnityObjectPool<MovableObject>.Element FindBulletElement(MovableObject bullet)
        {
            if (null == bullet)
                return default;

            var bpool = this.GetBulletPool(bullet.Tag);
            if (null == bpool)
                return default;
            
            var node = bpool.UsedFirst;
            while (null != node)
            {
                var elem = node.Value;
                if (elem.Object == bullet)
                    return elem;
                node = node.Next;
            }

            return default;
        }
        public void ClearBullets()
        {
            foreach (var bpool in this.bulletPools)
                if (null != bpool)
                    bpool.UnuseAll();
        }

        public void Setup(int bulletCapacity = default)
        {
            var timeMs = 0l;
            var phases = this.balance?.phases;
            var shooterMax = 0;
            this.phaseLast = Mathf.Max((phases?.Count ?? 0) - 1, 0);
            if (null != phases)
            {
                for (int phaseNumber = 0; phaseNumber <= this.phaseLast; ++phaseNumber)
                {
                    var phase = phases[phaseNumber];
                    if (null == phase)
                        continue;

                    phase.Setup(phase: phaseNumber, startMs: timeMs, endMs: timeMs + phase.durationMs);
                    timeMs += phase.durationMs;

                    var shooterCount = phase.shoots?.Count ?? 0;
                    if (shooterMax < shooterCount)
                        shooterMax = shooterCount;
                }
            }

            if (this.shooters.Capacity < shooterMax)
                this.shooters.Capacity = shooterMax;

            this.onCreateBulletDelCache ??= this.OnCreateBullet;
            foreach (var bpool in this.bulletPools)
            {
                if (null == bpool)
                    continue;

                bpool.OnCreate -= this.onCreateBulletDelCache;
                bpool.OnCreate += this.onCreateBulletDelCache;
                if (bpool.Capacity < bulletCapacity)
                    bpool.Capacity = bulletCapacity;
            }
        }

        void OnCreateBullet(UnityObjectPool<MovableObject>.Element elem)
        {
            var btype = elem.PoolType;
            var bullet = elem.Object;
            bullet.Tag = btype;
            var binfo = this.GetBulletInfo(btype);
            bullet.Info = binfo;
            var size = (bullet.Radius - (binfo?.Padding ?? 0)) * 2;
            SpriteScaler.SetSize
            (
                target: bullet.Transform,
                sprite: binfo?.Sprite,
                value: new Vector2(x: size, y: size)
            );
        }
        Action<UnityObjectPool<MovableObject>.Element> onCreateBulletDelCache;

        public void Play()
        {
            this.Dispose();
            this.run = true;
            this.timeMs = 0;
            this.PhaseNumber = 0;
            this.Sample(0, this.collidables);
            this.onPlay?.Invoke(true);
        }

        public void Stop()
        {
            if (!this.run)
                return;

            this.run = false;
            this.onPlay?.Invoke(false);
        }

        public void Dispose()
        {
            this.Stop();
            this.ResetShooters(null);
            this.ClearBullets();
        }

        void Start()
        {
            this.collidables = new LinkedList<ICollidable>();
            if (null != this.player)
            {
                this.player.Setup(this);
                this.collidables.AddLast(this.player);
                this.Player = this.player;
            }
            this.Setup();
            this.Play();
        }

        void Update()
        {
            if (!this.run)
                return;

            var deltaTime = Time.deltaTime;
            var deltaTimeMs = (long)(deltaTime * 1000);

            if (null != this.player)
            {
                this.player.Sample(deltaTime);
            }

            this.Sample(deltaTimeMs, this.collidables);
        }

        public void Sample(long deltaTimeMs, LinkedListEnumerable<ICollidable> collidables = default)
        {
            if (!this.run)
                return;

            while (!this.IsPhaseLast() && null != this.phase && this.phase.endMs < this.timeMs + deltaTimeMs)
            {
                var passedMs = this.phase.endMs - this.timeMs;
                
                if (0 < passedMs)
                {
                    this.OnSampleShoot(deltaTimeMs: passedMs);
                    this.OnSampleMove(deltaTimeMs: passedMs, collidables: collidables);
                    if (!this.run)
                        return;
                }

                this.timeMs = this.phase.endMs;
                deltaTimeMs -= passedMs;
                ++this.PhaseNumber;
            }

            this.timeMs += deltaTimeMs;
            this.OnSampleShoot(deltaTimeMs: deltaTimeMs);
            this.OnSampleMove(deltaTimeMs: deltaTimeMs, collidables: collidables);
        }

        public const int MIN_SHOOT_DELAY = 10;
        void OnSampleShoot(long deltaTimeMs)
        {
            if (null == this.phase)
                return;

            var shoots = this.phase.shoots;
            for (int n = 0, nMax = shoots?.Count ?? 0; n < nMax; ++n)
            {
                var shoot = shoots[n];
                if (null == shoot)
                    continue;

                var shooter = this.GetShooter(n);
                if (shooter.done)
                    continue;

                try
                {
                    shooter.delayMs -= deltaTimeMs;
                    if (0 >= shooter.delayMs)
                    {
                        this.OnSampleFire(shoot);
                        if (!shoot.repeat)
                        {
                            shooter.done = true;
                            continue;
                        }

                        var delayMs = MIN_SHOOT_DELAY > shoot.delayMs ? MIN_SHOOT_DELAY : shoot.delayMs;
                        shooter.delayMs += delayMs;
                        while (0 >= shooter.delayMs)
                        {
                            this.OnSampleFire(shoot);
                            shooter.delayMs += delayMs;
                        }
                    }
                }
                finally
                {
                    this.shooters[n] = shooter;
                }
            }
        }

        ICollidable _player_icollidable;
        public ICollidable Player
        {
            set => this._player_icollidable = value;
            get => this._player_icollidable;
        }

        [SerializeField] RectTransform shootingZone;
        public RectTransform ShootingZone => this.shootingZone;

        void OnSampleFire(BalanceInfo.ShootInfo shoot)
        {
            var bpool = this.GetBulletPool(shoot?.type ?? 0);
            if (null == bpool)
                return;

            var sizeHalf = Helper.GetCenteredLocalRect(this.shootingZone).size * 0.5f;
            var center = (Vector2)this.shootingZone.localPosition;
            var playerPoint = this.Player?.Point ?? Vector2.zero;

            var count = shoot?.count ?? 0;
            var limit = shoot?.limit ?? 0;
            if (0 < limit)
            {
                var remain = limit - bpool.UsedCount;
                if (remain < count)
                    count = remain;
            }

            for (int n = 0; n < count; ++n)
            {
                var elem = bpool.Use(1);
                var bullet = elem.Object;

                var side = Random.Range(0, 4);
                var point = center;

                switch (side)
                {
                    case 0: // TOP
                        point.x += Random.Range(-sizeHalf.x, +sizeHalf.x);
                        point.y += sizeHalf.y;
                        break;
                    case 1: // BOTTOM
                        point.x += Random.Range(-sizeHalf.x, +sizeHalf.x);
                        point.y -= sizeHalf.y;
                        break;
                    case 2: // LEFT
                        point.x -= sizeHalf.x;
                        point.y += Random.Range(-sizeHalf.y, +sizeHalf.y);
                        break;
                    case 3: // RIGHT
                        point.x += sizeHalf.x;
                        point.y += Random.Range(-sizeHalf.y, +sizeHalf.y);
                        break;
                }

                bullet.Point = point;
                bullet.Direction = shoot.targeting ? (playerPoint - point).normalized : -(point - center).normalized;
                this.onFire?.Invoke(elem);
            }
        }

        [SerializeField] RectTransform boundary;
        public RectTransform Boundary => this.boundary;

        void OnSampleMove(long deltaTimeMs, LinkedListEnumerable<ICollidable> collidables)
        {
            var deltaTime = deltaTimeMs / 1000f;
            var rect = Helper.GetCenteredLocalRect(this.boundary);

            for (int type = 0, nMax = this.bulletPools.Count; type < nMax; ++type)
            {
                var bpool = this.bulletPools[type];
                var node = null != bpool ? bpool.UsedFirst : default;
                while (null != node)
                {
                    var elem = node.Value;
                    node = node.Next;

                    var bullet = elem ? elem.Object : default;
                    if (null == bullet)
                        continue;

                    var hit = bullet.Sample(deltaTime: deltaTime, collidables: collidables);
                    if (null != hit)
                    {
                        if (hit == this.Player)
                        {
                            this.onFault?.Invoke(elem);
                            if (!this.run)
                                return;
                        }
                        continue;
                    }

                    if (!rect.Contains(bullet.Point))
                    {
                        this.Dodge(elem);
                        if (!this.run)
                            return;
                    }
                }
            }
        }

        public void Dodge(UnityObjectPool<MovableObject>.Element elem)
        {
            if (null == elem)
                return;

            elem.Dispose();
            ++this.dodgeCount;
            this.onDodge?.Invoke(elem);
        }

        public void DodgeAll()
        {
            for (int type = 0, nMax = this.bulletPools.Count; type < nMax; ++type)
            {
                var bpool = this.bulletPools[type];
                var node = null != bpool ? bpool.UsedFirst : default;
                while (null != node)
                {
                    var elem = node.Value;
                    node = node.Next;
                    this.Dodge(elem);
                }
            }
        }

        ulong pauseStatus;
        public bool Paused => 0 != this.pauseStatus;
        public void SetPause(bool pause, int stateIndex = 0)
        {
            if (stateIndex < 0 || 63 < stateIndex)
            {
                Debug.LogError($"DODSM.SET_PAUSE:INVALID_S_INDEX:{stateIndex}, PAUSE:{pause}");
                return;
            }

            var statusPrev = this.pauseStatus;
            var prev = 0 != statusPrev;

            if (pause)
                this.pauseStatus |= 1ul << stateIndex;
            else
                this.pauseStatus &= ~(1ul << stateIndex);

            var next = 0 != this.pauseStatus;
            if (prev == next)
                return;

            this.enabled = !next;
            this.onPause?.Invoke(next);
        }

#if UNITY_EDITOR
        void OnDrawGizmos() => this.OnDrawGizmos(false);
        void OnDrawGizmosSelected() => this.OnDrawGizmos(true);

        protected virtual void OnDrawGizmos(bool selected)
        {
            var restoreMatrix = Gizmos.matrix;
            var restoreColor = Gizmos.color;

            try
            {
                if (null != this.shootingZone)
                {
                    var zoneSize = this.shootingZone.rect.size;
                    Gizmos.matrix = this.shootingZone.localToWorldMatrix;
                    Gizmos.color = selected ? new Color(1, 1, 0) : new Color(1, 1, 0.75f);
                    Gizmos.DrawWireCube(Vector3.zero, new(zoneSize.x, zoneSize.y, 0));
                }

                if (null != this.boundary)
                {
                    var boundSize = this.boundary.rect.size;
                    Gizmos.matrix = this.boundary.localToWorldMatrix;
                    Gizmos.color = selected ? new Color(1, 0, 0) : new Color(1, 0.5f, 0.5f);
                    Gizmos.DrawWireCube(Vector3.zero, new(boundSize.x, boundSize.y, 0));
                }
            }
            finally
            {
                Gizmos.matrix = restoreMatrix;
                Gizmos.color = restoreColor;
            }
        }
#endif// UNITY_EDITOR
    }
}
