namespace DSAProblems.DataStructures;

public class BSTNode
{
    public int Value { get; set; }
    public BSTNode? Left { get; set; }
    public BSTNode? Right { get; set; }

    public BSTNode(int value) => Value = value;
}

public class BinarySearchTree
{
    private BSTNode? _root;

    public void Insert(int value) => _root = Insert(_root, value);

    private BSTNode Insert(BSTNode? node, int value)
    {
        if (node == null) return new BSTNode(value);
        if (value < node.Value) node.Left = Insert(node.Left, value);
        else if (value > node.Value) node.Right = Insert(node.Right, value);
        return node;
    }

    public bool Search(int value) => Search(_root, value);

    private bool Search(BSTNode? node, int value)
    {
        if (node == null) return false;
        if (value == node.Value) return true;
        return value < node.Value ? Search(node.Left, value) : Search(node.Right, value);
    }

    // In-order: Left, Root, Right → gives sorted output
    public List<int> InOrder()
    {
        var result = new List<int>();
        InOrder(_root, result);
        return result;
    }

    private void InOrder(BSTNode? node, List<int> result)
    {
        if (node == null) return;
        InOrder(node.Left, result);
        result.Add(node.Value);
        InOrder(node.Right, result);
    }

    // Pre-order: Root, Left, Right
    public List<int> PreOrder()
    {
        var result = new List<int>();
        PreOrder(_root, result);
        return result;
    }

    private void PreOrder(BSTNode? node, List<int> result)
    {
        if (node == null) return;
        result.Add(node.Value);
        PreOrder(node.Left, result);
        PreOrder(node.Right, result);
    }

    public int Height() => Height(_root);

    private int Height(BSTNode? node)
    {
        if (node == null) return 0;
        return 1 + Math.Max(Height(node.Left), Height(node.Right));
    }
}
