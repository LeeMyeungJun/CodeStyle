#if DEVELOPMENT_BUILD || UNITY_EDITOR
#define LOG_DODGE
#endif// DEVELOPMENT_BUILD || UNITY_EDITOR
using UnityEngine;

namespace Project.Dodge
{
    public partial class Simulator
    {
        public static class Helper
        {
            public static Rect GetCenteredLocalRect(RectTransform transform)
            {
                if (!transform)
                    return default;

                var rect = transform.rect;
                var pivot = transform.pivot;
                var size = rect.size;
                var min = -size;
                min.Scale(pivot);
                rect.min = min;
                return rect;
            }
        }
    }
}
