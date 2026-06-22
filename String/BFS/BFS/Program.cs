Console.WriteLine("Hello, World!");
Graph g = new Graph(4);
g.AddEdge(0, 1);
g.AddEdge(0, 2);
g.AddEdge(1, 2);
g.AddEdge(2, 0);
g.AddEdge(2, 3);
g.AddEdge(3, 3);
g.BFS(2);


public class Graph
{
    private int _vertices;
    private List<int>[] _adjacencyList;

    public Graph(int vertices)
    {
        _vertices = vertices;
        _adjacencyList = new List<int>[vertices];
        for (int i = 0; i < vertices; i++)
        {
            _adjacencyList[i] = new List<int>();
        }
    }

    public void AddEdge(int source, int destination)
    {
        _adjacencyList[source].Add(destination);
    }

    public void BFS(int startVertex)
    {
        for (int i = 0; i < _adjacencyList.Length; i++)
        {
            Console.Write($"Vertex {i}: ");
            foreach (int neighbor in _adjacencyList[i])
            {
                Console.Write(neighbor + " ");
            }
            Console.WriteLine();
        }
        bool[] visited = new bool[_vertices];
        Queue<int> queue = new Queue<int>();
        visited[startVertex] = true;
        queue.Enqueue(startVertex);
        Console.WriteLine("BFS travesal starting from vertex " + startVertex + ":");
        while (queue.Count > 0)
        {
            int currentVertex = queue.Dequeue();
            Console.Write(currentVertex + " ");
            foreach (var neighbor in _adjacencyList[currentVertex])
            {
                if (!visited[neighbor])
                 {
                    visited[neighbor] = true;
                    queue.Enqueue(neighbor);
                }
            }
        }
        Console.WriteLine();
    }
}