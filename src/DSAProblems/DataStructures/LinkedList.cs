namespace DSAProblems.DataStructures;

// Singly Linked List implementation
public class Node<T>
{
    public T Value { get; set; }
    public Node<T>? Next { get; set; }

    public Node(T value)
    {
        Value = value;
        Next = null;
    }
}

public class SinglyLinkedList<T>
{
    private Node<T>? _head;
    public int Count { get; private set; }

    public void AddFirst(T value)
    {
        var node = new Node<T>(value) { Next = _head };
        _head = node;
        Count++;
    }

    public void AddLast(T value)
    {
        var node = new Node<T>(value);
        if (_head == null) { _head = node; Count++; return; }
        var current = _head;
        while (current.Next != null) current = current.Next;
        current.Next = node;
        Count++;
    }

    public bool Remove(T value)
    {
        if (_head == null) return false;
        if (EqualityComparer<T>.Default.Equals(_head.Value, value))
        {
            _head = _head.Next;
            Count--;
            return true;
        }
        var current = _head;
        while (current.Next != null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Next.Value, value))
            {
                current.Next = current.Next.Next;
                Count--;
                return true;
            }
            current = current.Next;
        }
        return false;
    }

    public bool Contains(T value)
    {
        var current = _head;
        while (current != null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Value, value)) return true;
            current = current.Next;
        }
        return false;
    }

    public void Reverse()
    {
        Node<T>? prev = null;
        var current = _head;
        while (current != null)
        {
            var next = current.Next;
            current.Next = prev;
            prev = current;
            current = next;
        }
        _head = prev;
    }

    public override string ToString()
    {
        var values = new System.Collections.Generic.List<string>();
        var current = _head;
        while (current != null)
        {
            values.Add(current.Value?.ToString() ?? "null");
            current = current.Next;
        }
        return string.Join(" -> ", values);
    }
}
