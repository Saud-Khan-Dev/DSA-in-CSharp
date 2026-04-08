namespace DSA_Implentaion.DSA;

public class DoublyLinkedListNode
{
    public int Val;
    public DoublyLinkedListNode? Next;
    public DoublyLinkedListNode? Pre;

    public DoublyLinkedListNode(int val = 0, DoublyLinkedListNode? pre = null, DoublyLinkedListNode? next = null)
    {
        Pre = pre;
        Val = val;
        Next = next;
    }

}

public class DoublyLinkedList
{
    private DoublyLinkedListNode? _node;

    public void InsertAtStart(int value)
    {
        var newNode = new DoublyLinkedListNode(value);
        if (_node == null)
        {
            _node = newNode;
        }
        else
        {
            newNode.Next = _node;
            _node.Pre = newNode;
            _node = newNode;
        }
    }


    public void InsertAtEnd(int value)
    {
        var newNode = new DoublyLinkedListNode(value);
        if (_node == null)
        {
            _node = newNode;
        }

        var current = _node;
        while (current.Next != null)
        {
            current = current.Next;
        }

        current.Next = newNode;
        newNode.Pre = current;
    }


    public void DeleteAtStart()
    {
        _node = _node?.Next;
    }

    public void DeleteAtEnd()
    {
        var current = _node;
        DoublyLinkedListNode? previous = null;
        while (current?.Next != null)
        {
            previous = current;
            current = current.Next;
        }
        previous?.Next = null;
    }
    public void Print()
    {
        var current = _node;
        while (current != null)
        {
            Console.WriteLine($" {current.Val} ");
            current = current.Next;
        }
    }
}

