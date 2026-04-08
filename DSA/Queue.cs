

namespace DSA_Implentaion.DSA;

public class Queue
{
   public Node? First { get; set; }
   public Node? Last { get; set; }
   public int Length { get; private set; }

   public Queue()
   {
      First = null;
      Last = null;
   }

   public void Enqueue(int value)
   {
      var newNode = new Node(value);

      if (First == null)
      {
         First = newNode;
         Last = newNode;
      }
      else
      {
         Last!.Next = newNode;
         Last = newNode;
      }

      Length++;


   }

   public Node? Dequeu()
   {
      var deletedNode = First;
      First = First?.Next;

      Length--;
      return deletedNode;
   }

   public Node? Peek() => First;

   public void Traverse()
   {
      var current = First;
      while (current != null)
      {
         Console.WriteLine(current.Data);
         current = current.Next;
      }
   }

}