using System.Collections.Generic;

namespace Project.Dodge
{
    public readonly struct LinkedListEnumerable<T>
    {
        readonly LinkedList<T> list;
        public bool IsValid => null != this.list;

        public LinkedListEnumerable(LinkedList<T> list) => this.list = list;

        public LinkedList<T>.Enumerator GetEnumerator() => this.list.GetEnumerator();

        public static implicit operator LinkedListEnumerable<T>(LinkedList<T> thiz) => new(thiz);
    }
}
