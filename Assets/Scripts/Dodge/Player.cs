using UnityEngine;

namespace Project.Dodge
{
    public class Player : MonoBehaviour, ICollidable
    {
        [SerializeField] Controller controller;
        public Controller Controller => this.controller;

        [SerializeField] float radius = 0.5f;
        public float Radius => this.radius;

        [SerializeField] float speed = 5f;

        Simulator simulator;
        public void Setup(Simulator simulator)
        {
            this.simulator = simulator;
        }

        public Component Component => this;

        public Vector2 Point
        {
            set => this.transform.localPosition = value;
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

        public void Sample(float deltaTime)
        {
            if (!this.controller)
                return;

            var direction = this.controller.Direction;
            if (direction.sqrMagnitude < float.Epsilon)
                return;

            var nextPoint = this.Point + direction * (this.speed * deltaTime);

            if (this.simulator)
            {
                var boundary = Simulator.Helper.GetCenteredLocalRect(this.simulator.Boundary);
                nextPoint.x = Mathf.Clamp(nextPoint.x, boundary.xMin + this.radius, boundary.xMax - this.radius);
                nextPoint.y = Mathf.Clamp(nextPoint.y, boundary.yMin + this.radius, boundary.yMax - this.radius);
            }

            this.Point = nextPoint;
        }
    }
}
