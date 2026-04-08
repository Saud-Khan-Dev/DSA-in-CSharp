namespace DSA_Implentaion;
//Adejecency List
public class Graphs
{
    private Dictionary<string, List<string>> _graphs = new Dictionary<string, List<string>>();

    public void AddVertex(string vertex)
    {
        _graphs.Add(vertex, new List<string>());
    }

    public void AddEdge(string v1, string v2)
    {
        if (_graphs.ContainsKey(v1) && _graphs.ContainsKey(v2))
        {
            _graphs[v1].Add(v2);
            _graphs[v2].Add(v1);
        }
        else
        {
            Console.WriteLine("No Vertex Found");
        }

    }
    public void RemoveEdge(string v1, string v2)
    {
        if (_graphs.ContainsKey(v1))
            _graphs[v1].Remove(v2);

        if (_graphs.ContainsKey(v2))
            _graphs[v2].Remove(v1);

    }
    public void RemoveVertex(string v1)
    {
        if (!_graphs.ContainsKey(v1))
        {
            Console.WriteLine("No Vertex Found");
            return;
        }


        // Remove v1 from all adjacency lists
        foreach (var vertex in _graphs.Keys)
        {
            _graphs[vertex].Remove(v1);
        }

        // Remove the vertex itself
        _graphs.Remove(v1);
    }



    public void ShowGraph()
    {
        foreach (var node in _graphs)
        {
            Console.Write($"{node.Key} --> ");
            foreach (var edge in node.Value)
            {
                Console.Write($"[{edge}] ");
            }
            Console.WriteLine();
        }
    }


    //Graph Traversing

    //Depth First Traversal 
    //Recursive


    public List<string> DepthFirstTraversalRecursive(string startingVertex)
    {
        List<string> result = new List<string>();

        Dictionary<string, bool> visited = new Dictionary<string, bool>();
        foreach (var graphsKey in _graphs.Keys)
        {
            visited[graphsKey] = false;
        }
        void Helper(string v)
        {
            if (!_graphs.ContainsKey(v))
            {
                return;
            }
            visited[v] = true;
            result.Add(v);

            foreach (var neighbour in _graphs[v])
            {
                if (!visited[neighbour])
                {
                    Helper(neighbour);
                }
            }
        }
        Helper(startingVertex);
        return result;
    }
    //Depth First Traversal 
    //Iterative
    public List<string> DepthFirstTraversalIterative(string startingVertex)
    {
        List<string> result = new List<string>();

        Dictionary<string, bool> visited = new Dictionary<string, bool>();
        foreach (var graphsKey in _graphs.Keys)
        {
            visited[graphsKey] = false;
        }

        Stack<string> s = new Stack<string>();
        s.Push(startingVertex);
        visited[startingVertex] = true;

        while (s.Count != 0)
        {
            string vertex = s.Pop();
            result.Add(vertex);

            foreach (var s1 in _graphs[vertex])
            {
                if (!visited[s1])
                {
                    visited[s1] = true;
                    s.Push(s1);
                }
            }
        }
        return result;
    }


    //Breadth First Search

    public List<string> BreadthFirstSearch(string startingVertex)
    {
        List<string> result = new List<string>();

        Dictionary<string, bool> visited = new Dictionary<string, bool>();
        foreach (var graphsKey in _graphs.Keys)
        {
            visited[graphsKey] = false;
        }

        Queue<string> s = new Queue<string>();
        s.Enqueue(startingVertex);
        visited[startingVertex] = true;

        while (s.Count != 0)
        {
            string vertex = s.Dequeue();
            result.Add(vertex);

            foreach (var s1 in _graphs[vertex])
            {
                if (!visited[s1])
                {
                    visited[s1] = true;
                    s.Enqueue(s1);
                }
            }
        }
        return result;
    }





}

