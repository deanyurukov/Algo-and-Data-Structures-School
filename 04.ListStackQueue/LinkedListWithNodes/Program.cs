namespace LinkedListWithNodes;

class Node<T>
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

    public Node(T info, Node<T> next)
    {
        this.info = info;
        this.next = next;
    }

    public void InsertAfter(Node<T> nodeToInsert)
    {
        nodeToInsert.next = this.next;
        this.next = nodeToInsert;
    }

    public void InsertBefore(Node<T> nodeToInsert)
    {
        nodeToInsert.next = this;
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
        
        Node<int> node1 = new Node<int>(1);
        Node<int> node2 = new Node<int>(2);
        Node<int> node3 = new Node<int>(3);

        root = node1;
        
        root.InsertAfter(node2);
        root.InsertBefore(node3);
        
        root = node3;
        
        root.Print();
    }
}