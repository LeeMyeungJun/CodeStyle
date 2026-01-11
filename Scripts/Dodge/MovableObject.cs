using UnityEngine;

namespace Project.Dodge
{
    public class MovableObject : MonoBehaviour, ICollidable
    {
        public Component Component => this;

        [SerializeField] Transform transform;
        public Transform Transform => this.transform;

        public int Tag { get; set; }
        public BulletInfo Info { get; set; }

        public float Radius => this.Info ? this.Info.Radius : 0f;

        public Vector2 Point
        {
            set
            {
                var point = this.transform.localPosition;
                if (Mathf.Approximately(point.x, value.x) && Mathf.Approximately(point.y, value.y))
                    return;

                point.x = value.x;
                point.y = value.y;
                this.transform.localPosition = point;
            }
            get => this.transform.localPosition;
        }

        public bool Enter(Vector2 point, float radius)
        {
            var myPoint = this.Point;
            var myRadius = this.Radius;

            var distanceSq = (point - myPoint).sqrMagnitude;
            var radiiSq = (radius + myRadius) * (radius + myRadius);

            return distanceSq < radiiSq;
        }

        Vector2 direction;
        public Vector2 Direction
        {
            set => this.direction = value;
            get => this.direction;
        }

        public ICollidable Sample(float deltaTime, LinkedListEnumerable<ICollidable> collidables)
        {
            this.Point += this.direction * (this.Info.Speed * deltaTime);

            if (collidables.IsValid)
            {
                foreach (var collidable in collidables)
                {
                    if (null == collidable || this == collidable.Component)
                        continue;

                    if (this.Enter(collidable.Point, collidable.Radius))
                        return collidable;
                }
            }

            return null;
        }
    }
}
