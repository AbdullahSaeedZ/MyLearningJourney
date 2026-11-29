namespace _3__File_System_Directories_Example;

class TreeNode<T>
{
    public T Value { get; set; }
    public List<TreeNode<T>> Children { get; private set; }

    public TreeNode(T value)
    {
        Value = value;
        Children = new List<TreeNode<T>>();
    }

    public void AddChild(TreeNode<T> child)
    {
        Children.Add(child);
    }
}

class Tree<T>
{
    public TreeNode<T> Root { get; private set; }
    public Tree(T value)
    {
        Root = new TreeNode<T>(value);
    }
}


class Program
{
    static void Main(string[] args)
    {
        string path = "/home/abdullah/PhpstormProjects";

        Tree<string> course = new Tree<string>(path);
        AddSubDirsToNode(course.Root);
        PrintTree(course.Root);

    }

    static void AddSubDirsToNode(TreeNode<string> node)
    {
        string[] subDirs = Directory.GetDirectories(node.Value);
        foreach (string dir in subDirs)
        {
            // to skip jetbrains IDE dirs, just for better output visualization 
            if (dir.EndsWith(".idea"))
                continue;
            
            TreeNode<string> child = new TreeNode<string>(dir);
            node.AddChild(child);
            AddSubDirsToNode(child);
        }
    }
    
    static void PrintTree(TreeNode<string> node, string indent = " .")
    {
        Console.WriteLine($"{indent}{Path.GetFileName(node.Value)}/");
        foreach (TreeNode<string> child in node.Children)
        {
            PrintTree(child, indent + "   .");
        }
    }
}