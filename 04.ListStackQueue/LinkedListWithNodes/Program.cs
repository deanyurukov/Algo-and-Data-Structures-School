namespace LinkedListWithNodes;

class Node<T> where T : IComparable<T>
{
    public T info;
    public Node<T> next;

    public Node()
    {
        info = default(T);
        next = null;
    }
    
    public Node(T info)
    {
        this.info = info;
        next = null;
    }

    public Node<T> Insert(T info)
    {
        Node<T> node = new Node<T>(info);

        if (this.info.CompareTo(info) >= 0)
        {
            node.next = this;
            return node;
        }

        Node<T> current = this;

        while (current.next != null && current.next.info.CompareTo(info) < 0)
        {
            current = current.next;
        }

        node.next = current.next;
        current.next = node;

        return this;
    }

    public Node<T> Remove(T valueToRemove)
    {
        Node<T> current = this.next;
        Node<T> previous = this;

        if (this.info.Equals(valueToRemove))
        {
            return current;
        }
        
        while (current != null)
        {
            if (current.info.Equals(valueToRemove))
            {
                previous.next = current.next;
            }
            
            previous = current;
            current = current.next;
        }
        
        return this;
    }

    public void Print()
    {
        Console.WriteLine(this.info);

        if (this.next != null)
        {
            this.next.Print();
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Node<int> root = new Node<int>();
        
        Node<int> node1 = new Node<int>(4);

        root = node1;
        
        root = root.Insert(5);
        root = root.Insert(3);
        
        root.Print();
        
        root = root.Remove(3);
        root.Print();
    }
}