namespace DSA_Implentaion;

public class PriorityNode
{
    public int Value { get; set; }
    public int Priority { get; set; }
    public PriorityNode(int value, int priority)
    {
        Value = value;
        Priority = priority;
    }


}

public class MinBinaryHeapTree
{
    private List<PriorityNode> _elements = new()
{
    new PriorityNode(41, 5),
    new PriorityNode(39, 4),
    new PriorityNode(33, 3),
    new PriorityNode(27, 2),
    new PriorityNode(18, 1)
};
    public void Enqueu(int value, int priority)
    {
        var newComer = new PriorityNode(value, priority);

        _elements.Add(newComer);

        int idx = _elements.Count - 1;

        while (true)
        {
            int parentIdx = (idx - 1) / 2;

            if (newComer.Priority < _elements.ElementAt(parentIdx).Priority)
            {
                (_elements[parentIdx], _elements[idx]) = (_elements[idx], _elements[parentIdx]);
                idx = parentIdx;
            }
            else
            {
                break;
            }
        }

    }

    public PriorityNode Dequeu()
    {
        int length = _elements.Count - 1;
        var node = _elements[0];
        var end = _elements.Last();
        _elements.RemoveAt(length);
        _elements[0] = end;
        var element = _elements[0];
        int idx = 0;
        while (true)
         {
            var left = 2 * idx + 1;
            var right = 2 * idx + 2;
            int sawp = -1;
            PriorityNode? leftChild = null;
            PriorityNode? rightChild;

            if (left < length)
            {
                leftChild = _elements[left];
                if (leftChild.Priority < element.Priority)
                {
                    sawp = left;
                }
            }

            if (right < length)
            {
                rightChild = _elements[right];
                if (
                    (sawp == -1 && rightChild.Priority < element.Priority)
                    ||
                    sawp != -1 && rightChild.Priority < leftChild?.Priority
                    )
                {
                    sawp = right;
                }
            }

            if (sawp == -1)
            {
                break;
            }

            (_elements[idx], _elements[sawp]) = (_elements[sawp], element);
            idx = sawp;
        }


        return node;
    }

    public void Print()
    {
        foreach (var element in _elements)
        {
            Console.WriteLine($"{element.Value} ----- {element.Priority}");

        }
    }
}