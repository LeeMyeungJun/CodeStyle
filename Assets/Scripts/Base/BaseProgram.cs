using UnityEngine;

namespace Project.Base
{
    [DefaultExecutionOrder(20)]
    public abstract class BaseProgram : MonoBehaviour
    {
        public abstract bool Available { get; }

        public static implicit operator bool(BaseProgram thiz)
        {
            if (null == thiz)
                return false;
            
            var mono = (MonoBehaviour)thiz;
            if (!mono)
                return false;
            
            if (!thiz.Available)
                return false;

            return true;
        }

        protected virtual void OnDestroy() { }
    }
}
