namespace LinkedListWithNodes;

class Node<T>
{
    public int key;
    public T info;
    public Node<T> next;

    public Node(int key, T info)
    {
        this.key = key;
        this.info = info;
        next = null;
    }
}

class LinkedListWithNodes<T>
{
    private Node<T> L = null;

    public void AddFirst(int key, T info)
    {
        Node<T> newNode = new Node<T>(key, info);

        newNode.next = L;
        L = newNode;
    }
}

class Program
{
    static void Main(string[] args)
    {
        LinkedListWithNodes<int> list = new LinkedListWithNodes<int>();   
    }
}