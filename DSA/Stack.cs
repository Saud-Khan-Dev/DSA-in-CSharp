
namespace DSA_Implentaion;

public class Stack
{
  public Node? Top { get; set; }
  public Node? Buttom { get; set; }
  public int Length { get; set; }

  public Stack()
  {
    Top = null;
    Buttom = null;
  }

  public Node? Peek() => Top;

  public void Push(int value)
  {
    var newNode = new Node(
      value
      );
    Top = newNode;
    if (Length == 0)
    {
      Buttom = newNode;
    }
    Length++;
  }

  public Node? Pop()
  {

    if (Length == 0)
    {
      return null;
    }
    var deletedNode = Top;

    Top = deletedNode?.Next;
    Length--;
    return deletedNode;
  }

  public void Traverse()
  {
    var current = Top;
    Console.WriteLine("Top");

    while (current != null)
    {
      Console.WriteLine($"\n{current.Data}");
      current = current.Next;
    }
    Console.WriteLine("Bottom");

  }
}



//Array Simple implementation


// public class Stack
// {
//   private int top = -1;
//   private int[] elements;


//   public void Push(int value)
//   {
//     elements[++top] = value;
//   }

//   public void Peek()
//   {
//     Console.WriteLine(elements[top]);
//   }

//   public int Pop()
//   {
//     var deleted = elements[top--];
//     return deleted;
//   }
// }
