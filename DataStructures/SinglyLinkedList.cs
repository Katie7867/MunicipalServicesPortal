using System.Collections;

namespace MunicipalServicesMvc.DataStructures
{
    /// <summary>Minimal singly linked list; no arrays/lists used.</summary>
    public sealed class SinglyLinkedList<T> : IEnumerable<T>
    {
        public Node<T>? Head { get; private set; }
        public Node<T>? Tail { get; private set; }
        public int Count { get; private set; }

        public void AddLast(T item)
        {
            var n = new Node<T>(item);
            if (Head is null) Head = Tail = n;
            else { Tail!.Next = n; Tail = n; }
            Count++;
        }

        public bool Any() => Count > 0;

        public IEnumerator<T> GetEnumerator()
        {
            var cur = Head;
            while (cur is not null)
            {
                yield return cur.Value;
                cur = cur.Next;
            }
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
