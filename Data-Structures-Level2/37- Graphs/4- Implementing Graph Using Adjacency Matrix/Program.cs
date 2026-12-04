namespace _4__Implementing_Graph_Using_Adjacency_Matrix;

/*
 * ADJACENCY MATRIX VISUALIZATION (Based on your Main edges: A->B, A->C, B->D, C->D, B->E, D->E)
 * (Note: Check the slides to imagine how arrows map to grid cells)
 *
 *   ROWS = Source (From)  |  COLUMNS = Destination (To)
 *
 *        A   B   C   D   E   <-- Check a COLUMN top-to-bottom for IN-DEGREE (who points TO me?)
 *      +---+---+---+---+---+
 *    A | 0 | 1 | 1 | 0 | 0 |  --> A points to B, C (Out-Degree = 2)
 *    B | 0 | 0 | 0 | 1 | 1 |  --> B points to D, E (Out-Degree = 2)
 *    C | 0 | 0 | 0 | 1 | 0 |  --> C points to D    (Out-Degree = 1)
 *    D | 0 | 0 | 0 | 0 | 1 |  --> D points to E    (Out-Degree = 1)
 *    E | 0 | 0 | 0 | 0 | 0 |  --> E points to none (Out-Degree = 0)
 *      +---+---+---+---+---+
 *        ^
 *        Check a ROW left-to-right for OUT-DEGREE (who do I point TO?)
 */
class Graph
{
    public enum enGraphDirectionType
    {
        unDirected,
        Directed
    };

    private enGraphDirectionType _type;
    
    private int[,] _adjacencyMatrix;
    private Dictionary<string, int> _vertixIndex;

    // Initializes the graph type, creates an NxN matrix grid, and maps vertex names to grid indices.
    public Graph(List<string> vertices, enGraphDirectionType type)
    {
        _type = type;
        _adjacencyMatrix = new int[vertices.Count, vertices.Count];
        _vertixIndex = new Dictionary<string, int>();

        AssignIndexToVertices(vertices);
    }

    // Links each vertex string name (e.g., "A") to a numeric index (0, 1, 2...) for matrix lookup.
    private void AssignIndexToVertices(List<string> vertices)
    {
        for (int i = 0; i < vertices.Count; i++)
        {
            _vertixIndex[vertices[i]] = i;
        }
    }
    
    // Connects source to destination with a weight; mirrors the connection if the graph is undirected.
    public void AddEdge(string source, string destination, int weight = 1)
    {
        int srcIndex = _vertixIndex[source];
        int dstIndex = _vertixIndex[destination];

        if (_vertixIndex.ContainsKey(source) && _vertixIndex.ContainsKey(destination))
        {
            _adjacencyMatrix[srcIndex, dstIndex] = weight;
        
            if (_type == enGraphDirectionType.unDirected)
                _adjacencyMatrix[dstIndex, srcIndex] = weight;
        }
    }

    // Prints the matrix grid with vertex headers so you can see all connections and weights.
    public void DisplayGraph(string title)
    {
        Console.WriteLine(title);
        Console.Write("    ");
        foreach (KeyValuePair<string, int> pair in _vertixIndex)
        {
            Console.Write($"{pair.Key, -4}");
        }

        Console.WriteLine();
        for (int row = 0; row < _vertixIndex.Count; row++)
        {
            Console.Write($"{_vertixIndex.Keys.ElementAt(row), -4}");
            for (int col = 0; col < _vertixIndex.Count; col++)
            {
                string srcVertixKey = _vertixIndex.Keys.ElementAt(row);
                string dstVertixKey = _vertixIndex.Keys.ElementAt(col);
                
                Console.Write($"{_adjacencyMatrix[_vertixIndex[srcVertixKey], _vertixIndex[dstVertixKey]], -4}");
            }
            Console.WriteLine();
        }
    }

    // Counts incoming edges by scanning down the vertex's COLUMN (fixed col, looping rows).
    // Note: Check the slides to imagine how column values represent arrows pointing into this vertex, or above notes 
    public int GetInDegree(string vertix)
    {
        if (_vertixIndex.ContainsKey(vertix))
        {
            int count = 0;
            int vertixIndex = _vertixIndex[vertix];
        
            for (int row = 0; row < _vertixIndex.Count; row++)
            {
                if (_adjacencyMatrix[row, vertixIndex] > 0)
                    count++;
            }
            return count;
        }
        return -1;
    }

    // Counts outgoing edges by scanning across the vertex's ROW (fixed row, looping cols).
    // Note: Check the slides to imagine how row values represent arrows leaving from this vertex, or above notes 
    public int GetOutDegree(string vertix)
    {
        if (_vertixIndex.ContainsKey(vertix))
        {
            int count = 0;
            int vertixIndex = _vertixIndex[vertix];
        
            for (int col = 0; col < _vertixIndex.Count; col++)
            {
                if (_adjacencyMatrix[vertixIndex, col] > 0)
                    count++;
            }
            return count;
        }
        return -1;
    }

    // Checks if any direct edge exists between two vertices in either direction.
    public bool IsEdge(string src, string dst)
    {
        // Assumed any type, directed or undirected
        if (_vertixIndex.ContainsKey(src) && _vertixIndex.ContainsKey(dst))
        {
            int srcIndex = _vertixIndex[src];
            int dstIndex = _vertixIndex[dst];

            return _adjacencyMatrix[srcIndex, dstIndex] > 0 || _adjacencyMatrix[dstIndex, srcIndex] > 0;
        }

        return false;
    }

    // Deletes the edge between two vertices by resetting their matrix cells to 0.
    public void RemoveEdge(string src, string dst)
    {
        if (_vertixIndex.ContainsKey(src) && _vertixIndex.ContainsKey(dst))
        {
            int srcIndex = _vertixIndex[src];
            int dstIndex = _vertixIndex[dst];
            _adjacencyMatrix[srcIndex, dstIndex] = 0;
            _adjacencyMatrix[dstIndex, srcIndex] = 0;
        }
    }
}


class Program
{
    static void Main(string[] args)
    {
        // Create a list of vertices with string labels
        List<string> vertices = new List<string> { "A", "B", "C", "D","E" };


        //Example 1 in Slides: Undirected Graph
        // Create a new graph object with the specified vertices
        Graph graph1 = new Graph(vertices, Graph.enGraphDirectionType.unDirected);

        // Add some edges with default weights=1 between vertices
        graph1.AddEdge("A", "B", 1);  
        graph1.AddEdge("A", "C", 1);  
        graph1.AddEdge("B", "D", 1);  
        graph1.AddEdge("C", "D", 1);  
        graph1.AddEdge("B", "E", 1);  
        graph1.AddEdge("D", "E", 1);
       

        // Display the adjacency matrix with weights to visualize the graph
        graph1.DisplayGraph("Adjacency Matrix for Example1 (Undirected Graph):");

        Console.WriteLine("\n------------------------------\n");

        
        
        
        //Example 2
        // Create a new graph object with the specified vertices
        Graph graph2 = new Graph(vertices, Graph.enGraphDirectionType.Directed);

        // Add some edges with weights between vertices
        graph2.AddEdge("A", "A", 1);
        graph2.AddEdge("A", "B", 1);
        graph2.AddEdge("A", "C", 1);
        graph2.AddEdge("B", "E", 1);
        graph2.AddEdge("D", "B", 1);
        graph2.AddEdge("D", "C", 1);
        graph2.AddEdge("D", "E", 1);

        // Display the adjacency matrix with weights to visualize the graph
        graph2.DisplayGraph("Adjacency Matrix for Example2 (Directed Graph):");

       
        // Get and display the Indegree (number of edges) of vertex 'D'
        Console.WriteLine("\nInDegree of vertex D: " + graph2.GetInDegree("D"));

        // Get and display the Outdegree (number of edges) of vertex 'D'
        Console.WriteLine("\nOutDegree of vertex D: " + graph2.GetOutDegree("D"));
       
        Console.WriteLine("\n------------------------------\n");

        
        
        
        
        //Example 3 in Slides: Weighted Graph
        // Create a new graph object with the specified vertices
        Graph graph3 = new Graph(vertices, Graph.enGraphDirectionType.unDirected);

        // Add some edges with weights between vertices
        graph3.AddEdge("A", "B", 5);
        graph3.AddEdge("A", "C", 3);
        graph3.AddEdge("B", "D", 12);
        graph3.AddEdge("C", "D", 10);
        graph3.AddEdge("B", "E", 2);
        graph3.AddEdge("D", "E", 7);

        // Display the adjacency matrix with weights to visualize the graph
        graph3.DisplayGraph("Adjacency Matrix for Example3 (Weighted Graph):");

        // Check if there is an edge between 'A' and 'B' and display the result
        Console.WriteLine("\nIs there an edge between A and B in Graph3? " + graph3.IsEdge("A", "B"));

        // Check if there is an edge between 'A' and 'B' and display the result
        Console.WriteLine("\nIs there an edge between B and C in Graph3? " + graph3.IsEdge("B", "C"));

        // Check if there is an edge between 'A' and 'A' and display the result
        Console.WriteLine("\nIs there an edge between E and D in Graph3? " + graph3.IsEdge("E", "D"));

        // Check if there is an edge between 'A' and 'A' and display the result
        Console.WriteLine("\nIs there an edge between A and A in Graph3? " + graph3.IsEdge("A", "A"));

        // Get and display the Indegree (number of edges) of vertex 'A'
        Console.WriteLine("\nInDegree of vertex A: " + graph3.GetInDegree("A"));

        // Get and display the Indegree (number of edges) of vertex 'A'
        Console.WriteLine("\nOutDegree of vertex A: " + graph3.GetOutDegree("A"));

        Console.WriteLine("\n------------------------------\n");


        Console.WriteLine("\nRemoveing Edge between E and D:");
        // Remove the edge between 'E' and 'D'
        graph3.RemoveEdge("E", "D");

        // Display the updated adjacency matrix after removing the edge
        graph3.DisplayGraph("After Removeing Edge between E and D:");


        // Check if there is an edge between 'A' and 'A' and display the result
        Console.WriteLine("\nIs there an edge between E and D in Graph3? " + graph3.IsEdge("E", "D"));

    }
}