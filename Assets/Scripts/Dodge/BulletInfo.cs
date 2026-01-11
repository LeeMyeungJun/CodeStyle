using UnityEngine;

namespace Project.Dodge
{
    [CreateAssetMenu(fileName = "New BulletInfo", menuName = "Dodge/New BulletInfo")]
    public class BulletInfo : ScriptableObject
    {
        [SerializeField] float speed = 1;
        public float Speed => this.speed;

        [SerializeField] float radius = 0.5f;
        public float Radius => this.radius;

        [SerializeField] float padding;
        public float Padding => this.padding;

        [SerializeField] Sprite sprite;
        public Sprite Sprite => this.sprite;
    }
}
