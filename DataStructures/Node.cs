namespace MunicipalServicesMvc.DataStructures
{
    public sealed class Node<T>
    {
        public T Value { get; }
        public Node<T>? Next { get; internal set; }
        public Node(T value) => Value = value;
    }
}
