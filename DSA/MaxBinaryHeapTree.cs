namespace DSA_Implentaion;

public class MaxBinaryHeapTree
{
    private List<int> _elements = [41, 39, 33, 18, 27, 12];

    public void Insert(int value)
    {
        _elements.Add(value);
        var idx = _elements.Count - 1;
        while (true)
        {
            var parentIndx = (idx - 1) / 2;

            if (value > _elements.ElementAt(parentIndx))
            {
                var temp = _elements.ElementAt(parentIndx);
                _elements[parentIndx] = value;
                _elements[idx] = temp;
                idx = parentIndx;
            }
            else
            {
                break;
            }
        }

    }

    public int ExtractMax()
    {
        var max = _elements[0];
        var index = _elements.Count - 1;
        var end = _elements.Last();
        _elements.RemoveAt(index);
        _elements[0] = end;
        var idx = 0;
        var element = _elements[0];
        while (true)
        {
            int left = 2 * idx + 1;
            int right = 2 * idx + 2;
            int leftChild = 0, rightChild;
            int sawp = -1;

            if (left < index)
            {
                leftChild = _elements[left];
                if (leftChild > element)
                {
                    sawp = left;
                }
            }
            if (right < index)
            {
                rightChild = _elements[right];
                if ((sawp == -1 && rightChild > element) || (sawp != -1 && rightChild > leftChild))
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


        return max;
    }

    public void Print()
    {
        foreach (var element in _elements)
        {
            Console.WriteLine(element);

        }
    }
}