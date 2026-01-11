using UnityEngine;

namespace Project.Dodge
{
    public interface ICollidable
    {
        Component Component { get; }
        Vector2 Point { get; }
        float Radius { get; }
        bool Enter(Vector2 point, float radius);
    }
}
