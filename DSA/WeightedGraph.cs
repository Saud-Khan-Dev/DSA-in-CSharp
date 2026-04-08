namespace DSA_Implentaion;

public class WeightedGraph
{
    private Dictionary<string, List<Dictionary<string, int>>> _graphs = new();

    public void AddVertex(string vertex)
    {
        _graphs.Add(vertex, new List<Dictionary<string, int>>());
    }

    public void AddEdge(string v1, string v2, int weight)
    {
        _graphs[v1].Add(new Dictionary<string, int>
        {
            {
                v2, weight
            }
        });
        _graphs[v2].Add(new Dictionary<string, int>
        {
            {
                v1, weight
            }
        });
    }


    //Dijkstra
    public void ShortestPath(string starting, string end)
    {
        PriorityQueue<string, int> priorityQueue = new();
        Dictionary<string, int> distances = new();
        Dictionary<string, string> previous = new();

        // Initialization
        foreach (var vertex in _graphs.Keys)
        {
            distances[vertex] = vertex == starting ? 0 : int.MaxValue;
            previous[vertex] = string.Empty;
            priorityQueue.Enqueue(vertex, distances[vertex]);
        }

        while (priorityQueue.Count > 0)
        {
            var current = priorityQueue.Dequeue();

            if (current == end)
                break;

            // Visit neighbors
            foreach (var edge in _graphs[current])              // List<Dictionary<string,int>>
            {
                foreach (var neighbour in edge)                 // KeyValuePair<string,int>
                {
                    string nextNode = neighbour.Key;
                    int weight = neighbour.Value;

                    int newDist = distances[current] + weight;

                    if (newDist < distances[nextNode])
                    {
                        distances[nextNode] = newDist;
                        previous[nextNode] = current;

                        // Re-enqueue with updated priority
                        priorityQueue.Enqueue(nextNode, newDist);
                    }
                }
            }
        }

        // Print shortest path
        var path = new Stack<string>();
        var temp = end;

        while (!string.IsNullOrEmpty(temp))
        {
            path.Push(temp);
            temp = previous[temp];
        }

        Console.WriteLine("Shortest Path: " + string.Join(" -> ", path));
        Console.WriteLine("Total Distance: " + distances[end]);
    }
    public void ShowGraph()
    {
        foreach (var node in _graphs)
        {
            Console.Write($"{node.Key} --> ");
            foreach (var edge in node.Value)
            {
                foreach (var keyValuePair in edge)
                {
                    Console.Write($"[{keyValuePair.Key} == {keyValuePair.Value}] ");
                }
            }
            Console.WriteLine();
        }
    }

}