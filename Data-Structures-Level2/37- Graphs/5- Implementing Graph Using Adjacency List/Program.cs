namespace _5__Implementing_Graph_Using_Adjacency_List;


/*
 * ADJACENCY LIST VISUALIZATION (Example edges: A->B, A->C, B->D, C->D, B->E, D->E)
 * (Note: Check the slides to imagine how lists map to graph connections)
 *
 *   KEY (Vertex)  -->  VALUE (List of outgoing neighbors + weights)
 *
 *   [ "A" ]  -->  [ ("B", 1), ("C", 1) ]   (List length = 2 -> Out-Degree = 2)
 *   [ "B" ]  -->  [ ("D", 1), ("E", 1) ]   (List length = 2 -> Out-Degree = 2)
 *   [ "C" ]  -->  [ ("D", 1) ]             (List length = 1 -> Out-Degree = 1)
 *   [ "D" ]  -->  [ ("E", 1) ]             (List length = 1 -> Out-Degree = 1)
 *   [ "E" ]  -->  [ ]                      (List length = 0 -> Out-Degree = 0)
 *
 *   - OUT-DEGREE: Just check the length (.Count) of the vertex's own list.
 *   - IN-DEGREE:  Scan ALL lists in the dictionary and count how many contain this vertex.
 */
class Graph
{
    public enum enGraphDirectionType
    {
        unDirected,
        Directed
    };

    private enGraphDirectionType _type;
    
    private Dictionary<string, List<(string v, int w)>> _vertices;

    // Sets the graph direction type and initializes the dictionary that holds each vertex's neighbor list.
    public Graph(List<string> vertices, enGraphDirectionType type)
    {
        _type = type;
        _vertices = new Dictionary<string, List<(string v, int w)>>();

        InitializeVerticesAndLists(vertices);
    }

    // Creates a dictionary entry with an empty neighbor list for every vertex name.
    private void InitializeVerticesAndLists(List<string> vertices)
    {
        for (int i = 0; i < vertices.Count; i++)
        {
            _vertices[vertices[i]] = new List<(string, int)>();
        }
    }
    
    // Adds (destination, weight) to source's neighbor list; adds the reverse pair if undirected.
    public void AddEdge(string source, string destination, int weight = 1)
    {
        if (_vertices.ContainsKey(source) && _vertices.ContainsKey(destination))
        {
            _vertices[source].Add((destination, weight));
        
            if (_type == enGraphDirectionType.unDirected)
                _vertices[destination].Add((source, weight));
        }
    }

    // Loops through every vertex key and prints its list of connected neighbors and weights.
    public void DisplayGraph(string title)
    {
        Console.WriteLine(title);
        foreach (KeyValuePair<string, List<ValueTuple<string, int>>> pair in _vertices)
        {
            Console.Write($"{pair.Key} -> ");
            foreach ((string node, int weight) tuple in pair.Value)
            {
                Console.Write($"{tuple.node}({tuple.weight})  ");
            }
            Console.WriteLine();
        }
    }

    // Counts incoming edges by checking how many other vertices' lists contain this vertex.
    // Note: Check the slides or the diagram above to see why In-Degree requires scanning every list.
    public int GetInDegree(string vertix)
    {
        if (_vertices.ContainsKey(vertix))
        {
            return _vertices.Count(key => key.Value.Any(tuple => tuple.v == vertix));
        }
        return -1;
    }

    // Counts outgoing edges directly from the length (.Count) of this vertex's own neighbor list.
    // Note: Check the slides or the diagram above to see how a vertex's list holds all its outgoing arrows.
    public int GetOutDegree(string vertix)
    {
        if (_vertices.ContainsKey(vertix))
        {
            return _vertices[vertix].Count;
        }
        return -1;
    }

    // Checks if either vertex appears in the other's neighbor list (works for directed and undirected).
    public bool IsEdge(string src, string dst)
    {
        // Assumed any type, directed or undirected
        if (_vertices.ContainsKey(src) && _vertices.ContainsKey(dst))
            return _vertices[src].Any(tuple => tuple.v == dst) || _vertices[dst].Any(tuple => tuple.v == src);

        return false;
    }

    // Removes matching destination tuples from source's list (and the reverse if undirected).
    public void RemoveEdge(string src, string dst)
    {
        if (_vertices.ContainsKey(src) && _vertices.ContainsKey(dst))
        {
            _vertices[src].RemoveAll(node => node.v == dst);
            
            if (_type == enGraphDirectionType.unDirected)
                _vertices[dst].RemoveAll(node => node.v == src);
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