#if DEVELOPMENT_BUILD || UNITY_EDITOR
#define LOG_DODGE
#endif// DEVELOPMENT_BUILD || UNITY_EDITOR
using System;

namespace Project.Dodge
{
    public partial class Simulator
    {
        Action<bool> onPlay;
        public event Action<bool> OnPlay
        {
            add => this.onPlay += value;
            remove => this.onPlay -= value;
        }

        Action<int> onPhase;
        public event Action<int> OnPhase
        {
            add => this.onPhase += value;
            remove => this.onPhase -= value;
        }

        Action<UnityObjectPool<MovableObject>.Element> onFire;
        public event Action<UnityObjectPool<MovableObject>.Element> OnFire
        {
            add => this.onFire += value;
            remove => this.onFire -= value;
        }

        Action<UnityObjectPool<MovableObject>.Element> onDodge;
        public event Action<UnityObjectPool<MovableObject>.Element> OnDodge
        {
            add => this.onDodge += value;
            remove => this.onDodge -= value;
        }

        Action<UnityObjectPool<MovableObject>.Element> onFault;
        public event Action<UnityObjectPool<MovableObject>.Element> OnFault
        {
            add => this.onFault += value;
            remove => this.onFault -= value;
        }

        Action<bool> onPause;
        public event Action<bool> OnPause
        {
            add => this.onPause += value;
            remove => this.onPause -= value;
        }
    }
}
