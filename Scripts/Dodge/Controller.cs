#if DEVELOPMENT_BUILD || UNITY_EDITOR
#define LOG_DODGE
#endif// DEVELOPMENT_BUILD || UNITY_EDITOR
using UnityEngine;

namespace Project.Dodge
{
    public class Controller : MonoBehaviour
    {
        Vector2 direction;
        public Vector2 Direction => this.direction;

        void Update()
        {
            this.direction.x = Input.GetAxis("Horizontal");
            this.direction.y = Input.GetAxis("Vertical");

            if (1f < this.direction.sqrMagnitude)
                this.direction.Normalize();
        }
    }
}
