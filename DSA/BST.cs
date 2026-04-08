namespace DSA_Implentaion;

public class TreeNode
{
  public int Data { get; set; }
  public TreeNode? Right { get; set; }
  public TreeNode? Left { get; set; }

  public TreeNode(int data)
  {
    Data = data;
    Right = null;
    Left = null;
  }
}


public class BST
{
  public TreeNode? RootNode;

  public BST()
  {
    RootNode = null;
  }

  public void Insert(int value)
  {
    var newNode = new TreeNode(value);
    if (RootNode == null)
    {
      RootNode = newNode;
      return;
    }

    TreeNode current = RootNode;

    while (true)
    {

      if (current.Data < value)
      {
        if (current.Right == null)
        {
          current.Right = newNode;
          return;
        }

        current = current.Right;
      }
      else
      {
        if (current.Left == null)
        {
          current.Left = newNode;
          return;
        }

        current = current.Left;

      }

    }
  }
  public bool Search(int value)
  {
    TreeNode current = RootNode!;
    while (current != null)
    {
      if (current.Data == value)
      {
        return true;
      }
      if (current.Data < value)
      {
        current = current.Right;
      }
      else
      {
        current = current.Left;

      }
    }
    return false;
  }

  public void Remove(int value)
  {

    TreeNode? parent = null;
    TreeNode current = RootNode;


    //Finding The Node 

    while (current != null)
    {
      parent = current;
      if (current.Data < value)
      {
        current = current.Right;
      }
      current = current.Left;
    }

    if (current == null)
    {
      return;
    }

    // Two Childrens

    if (current.Left != null && current.Right != null)
    {
      // Find inorder successor (min in right subtree)

      TreeNode? successorParent = current;
      TreeNode? successor = current.Right;

      while (successor.Left != null)
      {
        successorParent = successor;
        successor = successor.Left;
      }
      // Copy successor value
      current.Data = successor.Data;

      //Now Delete Successor instead
      parent = successorParent;
      current = successor;
    }



    TreeNode? child = current.Left ?? current.Right;

    if (parent == null)
    {
      RootNode = child;
    }

    else if (parent.Left == child)
    {
      parent.Left = child;
    }
    else
    {
      parent.Right = child;
    }
  }


  //BST 
  public List<TreeNode> BreadthFirstSearch()
  {
    var queue = new Queue<TreeNode>();
    var visited = new List<TreeNode>();
    if (RootNode == null)
    {
      return visited;
    }
    queue.Enqueue(RootNode);

    while (queue.Count != 0)
    {
      var current = queue.Dequeue();
      visited.Add(current);

      if (current.Left != null)
      {
        queue.Enqueue(current.Left);
      }
      if (current.Right != null)
      {
        queue.Enqueue(current.Right);
      }
    }

    return visited;
  }

  // DFS
  // Pre-Order store the root node then visiting like to left unitl null and then Right (Parent left right)

  public List<TreeNode> DfsPreOrder()
  {
    var visited = new List<TreeNode>();
    if (RootNode == null)
    {
      return visited;
    }

    void Traverse(TreeNode node)
    {
      visited.Add(node);
      if (node.Left != null)
      {
        Traverse(node.Left);
      }

      if (node.Right != null)
      {
        Traverse(node.Right);
      }
    }
    Traverse(RootNode);
    return visited;
  }

  //Post-Order visiting like to left unitl null and then Right and then store the root node same as PreOrder but only sequence of root node (Left Right Parent)
  public List<TreeNode> DfsPostOrder()
  {
    var visited = new List<TreeNode>();
    if (RootNode == null)
    {
      return visited;
    }

    void Traverse(TreeNode node)
    {

      if (node.Left != null)
      {
        Traverse(node.Left);
      }

      if (node.Right != null)
      {
        Traverse(node.Right);
      }
      visited.Add(node);
    }
    Traverse(RootNode);
    return visited;
  }

  //InOrder same but only different is go to the Last of Left add it then Parent then Right like left Parent Right
  public List<TreeNode> DfsInOrder()
  {
    var visited = new List<TreeNode>();
    if (RootNode == null)
    {
      return visited;
    }

    void Traverse(TreeNode node)
    {

      if (node.Left != null)
      {
        Traverse(node.Left);
      }
      visited.Add(node);

      if (node.Right != null)
      {
        Traverse(node.Right);
      }

    }
    Traverse(RootNode);
    return visited;
  }
}