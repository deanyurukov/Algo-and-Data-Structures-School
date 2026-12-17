namespace ManualImplementation;

class DoubleTree<T> where T : IComparable<T>
{
    public T info;
    public DoubleTree<T> left;
    public DoubleTree<T> right;
    
    public DoubleTree()
    {
        info = default(T);
        left = null;
        right = null;
    }
    
    public DoubleTree(T info)
    {
        this.info = info;
        left = null;
        right = null;
    }

    private void InsertNode(DoubleTree<T> current, DoubleTree<T> node)
    {
        if (node.info.CompareTo(current.info) <= 0)
        {
            if (current.left == null)
            {
                current.left = node;
            }
            else
            {
                InsertNode(current.left, node);
            }
        }
        else if (node.info.CompareTo(current.info) > 0)
        {
            if (current.right == null)
            {
                current.right = node;
            }
            else 
            {
                InsertNode(current.right, node);
            }
        }
    }

    public void InsertInfo(T info)
    {
        DoubleTree<T> newNode = new DoubleTree<T>(info);
        InsertNode(this, newNode);
    }

    private DoubleTree<T> findNode(DoubleTree<T> current, T val)
    {
        if (current == null)
        {
            return null;
        }

        if (current.info.Equals(val))
        {
            return current;
        }

        DoubleTree<T> result = findNode(current.left, val);

        if (result != null)
        {
            return result;
        }

        return findNode(current.right, val);
    }

    public DoubleTree<T> Find(T value)
    {
        return findNode(this, value);
    }
}

class Program
{
    static void Main(string[] args)
    {
        DoubleTree<int> root = new DoubleTree<int>();
        DoubleTree<int> topElem = new DoubleTree<int>(5);
        
        root =  topElem;
        
        root.InsertInfo(9);
        root.InsertInfo(3);
        root.InsertInfo(10);

        Console.WriteLine(root.Find(90)?.info);
    }
}