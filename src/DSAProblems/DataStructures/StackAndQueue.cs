namespace DSAProblems.DataStructures;

// Stack using array
public class MyStack<T>
{
    private T[] _items;
    private int _top;

    public MyStack(int capacity = 16)
    {
        _items = new T[capacity];
        _top = -1;
    }

    public bool IsEmpty => _top == -1;
    public int Count => _top + 1;

    public void Push(T item)
    {
        if (_top == _items.Length - 1)
            Array.Resize(ref _items, _items.Length * 2);
        _items[++_top] = item;
    }

    public T Pop()
    {
        if (IsEmpty) throw new InvalidOperationException("Stack is empty.");
        return _items[_top--];
    }

    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Stack is empty.");
        return _items[_top];
    }
}

// Queue using two stacks
public class MyQueue<T>
{
    private readonly Stack<T> _inbox = new();
    private readonly Stack<T> _outbox = new();

    public bool IsEmpty => _inbox.Count == 0 && _outbox.Count == 0;
    public int Count => _inbox.Count + _outbox.Count;

    public void Enqueue(T item) => _inbox.Push(item);

    public T Dequeue()
    {
        if (IsEmpty) throw new InvalidOperationException("Queue is empty.");
        if (_outbox.Count == 0)
            while (_inbox.Count > 0)
                _outbox.Push(_inbox.Pop());
        return _outbox.Pop();
    }

    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Queue is empty.");
        if (_outbox.Count == 0)
            while (_inbox.Count > 0)
                _outbox.Push(_inbox.Pop());
        return _outbox.Peek();
    }
}
