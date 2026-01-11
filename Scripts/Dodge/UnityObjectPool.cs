using UnityEngine;

using System;
using System.Collections.Generic;

namespace Project.Dodge
{
    [Serializable]
    public class UnityObjectPool<T>
        where T : Component
    {
        [SerializeField] int poolType;
        public int PoolType => this.poolType;

        [SerializeField] T origin;
        public T Origin => this.origin;

        [SerializeField] Transform parent;
        public Transform Parent => this.parent;

        public class Element : IDisposable
        {
            public int PoolType { get; private set; }
            public T Object { get; private set; }
            public bool Used { get; private set; }

            public static implicit operator bool(Element thiz) => null != thiz && thiz.Object;
            public static implicit operator T(Element thiz) => thiz ? thiz.Object : default;

            public Element(int poolType, T obj)
            {
                this.PoolType = poolType;
                this.Object = obj;
                this.Used = false;
            }

            public void SetUsed(bool used)
            {
                if (this.Used == used)
                    return;

                this.Used = used;
                this.Object.gameObject.SetActive(used);
            }

            public void Dispose() => this.SetUsed(false);
        }

        [SerializeField] List<Element> pool = new();
        public int Capacity
        {
            get => this.pool.Capacity;
            set
            {
                if (value < this.pool.Count)
                {
                    var removeCount = this.pool.Count - value;
                    this.pool.RemoveRange(this.pool.Count - removeCount, removeCount);
                }

                if (this.pool.Capacity < value)
                    this.pool.Capacity = value;
            }
        }

        public int Count => this.pool.Count;
        public Element Get(int index) => -1 < index && index < this.pool.Count ? this.pool[index] : default;

        LinkedList<Element> used = new();
        public int UsedCount => this.used.Count;
        public LinkedListNode<Element> UsedFirst => this.used.First;

        public IEnumerator<Element> GetEnumerator() => this.used.GetEnumerator();

        Action<Element> onCreate;
        public event Action<Element> OnCreate
        {
            add => this.onCreate += value;
            remove => this.onCreate -= value;
        }

        public Element Use(int count = 1)
        {
            if (count <= 0)
                return default;

            Element elem = default;
            for (int n = 0; n < this.pool.Count; ++n)
            {
                elem = this.pool[n];
                if (elem.Used)
                    continue;

                elem.SetUsed(true);
                this.used.AddLast(elem);
                return elem;
            }

            if (!this.origin)
                return default;

            elem = new Element(this.poolType, UnityEngine.Object.Instantiate(this.origin, this.parent));
            this.pool.Add(elem);
            this.onCreate?.Invoke(elem);

            elem.SetUsed(true);
            this.used.AddLast(elem);
            return elem;
        }

        public void UnuseAll()
        {
            var node = this.used.First;
            while (null != node)
            {
                var elem = node.Value;
                elem.SetUsed(false);
                node = node.Next;
            }
            this.used.Clear();
        }
    }
}
