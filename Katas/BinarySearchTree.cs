namespace Katas;

public class BinarySearchTree<T> where T : IComparable<T>
{
    private Node? _root;

    public int Count { get; private set; }

    public void Insert(T value)
    {
        _root = Insert(_root, value);
        Count++;
    }

    public bool Contains(T value) => Search(_root, value) is not null;

    public T? FindMin()
    {
        if (_root is null)
            throw new InvalidOperationException("Tree is empty.");

        return FindMinNode(_root).Value;
    }

    public T? FindMax()
    {
        if (_root is null)
            throw new InvalidOperationException("Tree is empty.");

        return FindMaxNode(_root).Value;
    }

    public void Delete(T value)
    {
        if (Contains(value))
        {
            _root = Delete(_root, value);
            Count--;
        }
    }

    public T[] InOrderTraversal()
    {
        var result = new List<T>(Count);
        InOrderTraversal(_root, result);
        return result.ToArray();
    }

    public T[] PreOrderTraversal()
    {
        var result = new List<T>(Count);
        PreOrderTraversal(_root, result);
        return result.ToArray();
    }

    public T[] PostOrderTraversal()
    {
        var result = new List<T>(Count);
        PostOrderTraversal(_root, result);
        return result.ToArray();
    }

    private static Node? Insert(Node? node, T value)
    {
        if (node is null)
            return new Node(value);

        int cmp = value.CompareTo(node.Value);

        if (cmp < 0)
            node.Left = Insert(node.Left, value);
        else if (cmp > 0)
            node.Right = Insert(node.Right, value);

        return node;
    }

    private static Node? Search(Node? node, T value)
    {
        if (node is null)
            return null;

        int cmp = value.CompareTo(node.Value);

        if (cmp == 0) return node;
        if (cmp < 0) return Search(node.Left, value);
        return Search(node.Right, value);
    }

    private static Node FindMinNode(Node node)
    {
        while (node.Left is not null)
            node = node.Left;
        return node;
    }

    private static Node FindMaxNode(Node node)
    {
        while (node.Right is not null)
            node = node.Right;
        return node;
    }

    private static Node? Delete(Node? node, T value)
    {
        if (node is null)
            return null;

        int cmp = value.CompareTo(node.Value);

        if (cmp < 0)
        {
            node.Left = Delete(node.Left, value);
        }
        else if (cmp > 0)
        {
            node.Right = Delete(node.Right, value);
        }
        else
        {
            if (node.Left is null)
                return node.Right;
            if (node.Right is null)
                return node.Left;

            var successor = FindMinNode(node.Right);
            node.Value = successor.Value;
            node.Right = Delete(node.Right, successor.Value);
        }

        return node;
    }

    private static void InOrderTraversal(Node? node, List<T> result)
    {
        if (node is null) return;

        InOrderTraversal(node.Left, result);
        result.Add(node.Value);
        InOrderTraversal(node.Right, result);
    }

    private static void PreOrderTraversal(Node? node, List<T> result)
    {
        if (node is null) return;

        result.Add(node.Value);
        PreOrderTraversal(node.Left, result);
        PreOrderTraversal(node.Right, result);
    }

    private static void PostOrderTraversal(Node? node, List<T> result)
    {
        if (node is null) return;

        PostOrderTraversal(node.Left, result);
        PostOrderTraversal(node.Right, result);
        result.Add(node.Value);
    }

    private sealed class Node
    {
        public T Value { get; set; }
        public Node? Left { get; set; }
        public Node? Right { get; set; }

        public Node(T value) => Value = value;
    }
}
