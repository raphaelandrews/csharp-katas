namespace Katas;

public class LinkedList<T>
{
    private Node? _head;

    public int Count { get; private set; }

    public void AddLast(T value)
    {
        var node = new Node(value);

        if (_head is null)
        {
            _head = node;
        }
        else
        {
            var current = _head;
            while (current.Next is not null)
                current = current.Next;
            current.Next = node;
        }

        Count++;
    }

    public void AddFirst(T value)
    {
        var node = new Node(value) { Next = _head };
        _head = node;
        Count++;
    }

    public T RemoveFirst()
    {
        if (_head is null)
            throw new InvalidOperationException("List is empty.");

        var value = _head.Value;
        _head = _head.Next;
        Count--;
        return value;
    }

    public T RemoveLast()
    {
        if (_head is null)
            throw new InvalidOperationException("List is empty.");

        if (_head.Next is null)
        {
            var value = _head.Value;
            _head = null;
            Count--;
            return value;
        }

        var current = _head;
        while (current.Next!.Next is not null)
            current = current.Next;

        var lastValue = current.Next.Value;
        current.Next = null;
        Count--;
        return lastValue;
    }

    public bool Contains(T value)
    {
        var current = _head;
        while (current is not null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Value, value))
                return true;
            current = current.Next;
        }

        return false;
    }

    public int IndexOf(T value)
    {
        var current = _head;
        int index = 0;

        while (current is not null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Value, value))
                return index;
            current = current.Next;
            index++;
        }

        return -1;
    }

    public T[] ToArray()
    {
        var result = new T[Count];
        var current = _head;
        int i = 0;

        while (current is not null)
        {
            result[i++] = current.Value;
            current = current.Next;
        }

        return result;
    }

    public void Clear()
    {
        _head = null;
        Count = 0;
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            var current = _head;
            for (int i = 0; i < index; i++)
                current = current!.Next;

            return current!.Value;
        }
    }

    private sealed class Node
    {
        public T Value { get; }
        public Node? Next { get; set; }

        public Node(T value) => Value = value;
    }
}
