namespace DSA_Implentaion;

public class QueueUsingStack
{
  private Stack<int> _inStack = new();
  private Stack<int> _outStack = new();

  public int Count => _inStack.Count + _outStack.Count;


  public void Enqueue(int value)
  {
    _inStack.Push(value);
  }

  public int? Dequeu()
  {
    if (Count == 0)
    {
      return null;
    }
    ShiftIfNeeded();

    return _outStack.Pop();

  }

  public int Peek()
  {
    ShiftIfNeeded();
    return _outStack.Peek();
  }

  private void ShiftIfNeeded()
  {
    if (_outStack.Count == 0)
    {
      while (_inStack.Count > 0)
      {
        _outStack.Push(_inStack.Pop());
      }
    }
  }

}