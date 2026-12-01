namespace _4__Find_Operation_on_General_Tree;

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
    
    public TreeNode<T> Find(T nodeValue)
    {
        if (EqualityComparer<T>.Default.Equals(nodeValue, Value))
            return this;
        
        foreach (TreeNode<T> child in Children)
        {
            TreeNode<T> found = child.Find(nodeValue);
            if (found != null) return found;
        }
        return null;
    }
}

class Tree<T>
{
    public TreeNode<T> Root { get; private set; }
    public Tree(T value)
    {
        Root = new TreeNode<T>(value);
    }
    
    public TreeNode<T> Find(T nodeValue)
    {
        return Root.Find(nodeValue);;
    }
   
    
    void PrintTree(TreeNode<T> node, string indent = " .")
    {
        Console.WriteLine($"{indent}{node.Value}");
        foreach (TreeNode<T> child in node.Children)
        {
            PrintTree(child, indent + "   .");
        }
    }
    
    public void PrintTree( string indent = " .")
    {
        PrintTree(Root, indent);
    }
}


class Program
{
    static void Main(string[] args)
    {

        Tree<string> uni = new Tree<string>("PMAU");
        
        uni.Root.AddChild(new TreeNode<string>("Administration"));
        uni.Root.AddChild(new TreeNode<string>("Computing"));
        uni.Root.AddChild(new TreeNode<string>("Informatics"));
        
        uni.Root.Children[0].AddChild(new TreeNode<string>("Nasser"));
        uni.Root.Children[0].AddChild(new TreeNode<string>("Ali"));
        uni.Root.Children[1].AddChild(new TreeNode<string>("Abdullah"));
        uni.Root.Children[1].AddChild(new TreeNode<string>("Fawaz"));
        uni.Root.Children[2].AddChild(new TreeNode<string>("Khalid"));
        uni.Root.Children[2].AddChild(new TreeNode<string>("Rahaf"));
        
        uni.PrintTree();

        Console.WriteLine("\n\nFinding Abdullah...");
        if (uni.Find("Abdullah") != null)
            Console.WriteLine("Abdullah was found");
        else
        {
            Console.WriteLine("not found");
        }
        
        Console.WriteLine("\n\nFinding DBA...");
        if (uni.Find("DBA") != null)
            Console.WriteLine("DBA was found");
        else
        {
            Console.WriteLine("not found");
        }

    }

    
    
    
}