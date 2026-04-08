namespace DSA_Implentaion.DSA;

public class SingleListNode
{
    public int Val;
    public SingleListNode? Next;
    public SingleListNode(int val = 0, SingleListNode? next = null)
    {
        Val = val;
        Next = next;
    }
}

public class SinglyLinkedList
{

    private SingleListNode? _listNode = new SingleListNode();

    public void InsertAtStart(int value)
    {
        var newNode = new SingleListNode(value);

        if (_listNode == null)
        {
            _listNode = newNode;
        }

        newNode.Next = _listNode;
        _listNode = newNode;

    }

    public void InsertAtEnd(int value)
    {
        var newNode = new SingleListNode(value);
        if (_listNode == null)
        {
            _listNode = newNode;
            return;
        }
        var current = _listNode;
        while (current.Next != null)
        {
            current = current.Next;
        }
        current.Next = newNode;

    }

    public void DeleteAtStart()
    {
        if (_listNode == null)
        {
            return;
        }
        _listNode = _listNode.Next;
    }

    public void DeleteAtEnd()
    {
        var current = _listNode;
        SingleListNode? previous = null;

        while (current?.Next != null)
        {
            previous = current;
            current = current.Next;
        }

        previous?.Next = null;

    }

    public void Print()
    {
        var current = _listNode;

        while (current != null)
        {
            Console.Write($" {current.Val} ");
            current = current.Next;
        }
    }

}