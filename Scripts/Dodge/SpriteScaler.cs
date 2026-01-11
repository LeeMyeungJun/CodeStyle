using UnityEngine;

namespace Project.Dodge
{
    public static class SpriteScaler
    {
        public static void SetSize(Transform target, Sprite sprite, Vector2 value)
        {
            if (!target || !sprite)
                return;

            var spriteSize = sprite.bounds.size;
            target.localScale = new Vector3(
                x: value.x / spriteSize.x,
                y: value.y / spriteSize.y,
                z: 1
            );
        }
    }
}
