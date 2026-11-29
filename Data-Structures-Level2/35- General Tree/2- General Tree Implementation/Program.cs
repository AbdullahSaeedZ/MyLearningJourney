/*
================================================================================
Lesson 4: General Tree Implementation & Recursive Traversal
================================================================================

1. THE PROBLEM (A LOOP CANNOT WALK AN UNKNOWN DEPTH OF BRANCHES):
- In a Linked List, a while (current != null) loop walks straight down one path.
- Now ask yourself: In a General Tree where each node has a List<TreeNode<T>>
  of children—and those children have their own children 5 or 50 levels deep—how
  do you visit every single node without knowing the tree's depth ahead of time?!
- Nested for loops fail because you cannot predict how deep the branches go.


2. CORE IDEA (RECURSION + CALL STACK = AUTOMATIC TREE TRAVERSAL):
- Every child node plus its descendants is a smaller General Tree (a subtree).
- Because the structure repeats at every level, one recursive method handles
  the entire tree:
  1. Process the current node (node.Value).
  2. Loop through node.Children and call PrintTree on each child.
  3. Base Case (implicit): When a leaf node is reached, node.Children is empty
     (Count == 0), so the foreach loop skips and recursion unwinds back up.

  How PrintTree Walks Your Company Tree (Depth-First):
                 [ CEO ]              1. Print CEO -> recurse into CFO
               /    |    \            2. Print CFO -> recurse into Accountant
          [ CFO ] [CTO] [CMO]         3. Print Accountant -> 0 children (Base Case!)
           /      /   \      \        4. Unwind to CEO -> recurse into CTO -> Developer, UX Designer
  [Accountant] [Dev] [UX] [Social]    5. Unwind to CEO -> recurse into CMO -> Social Media Manager

  Console Output:
   CEO
      CFO
         Accountant
      CTO
         Developer
         UX Designer
      CMO
         Social Media Manager
================================================================================
*/

using System;
using System.Collections.Generic;

namespace _2__General_Tree_Implementation;

// Represents a single node in a General Tree (holds 1 value and 0 to N children)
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
        // Creating the company tree with "CEO" as the single Root node
        Tree<string> company = new Tree<string>("CEO");

        // Creating Level 1 children of the Root (the C-level executives)
        TreeNode<string> cfo = new TreeNode<string>("CFO");
        TreeNode<string> cto = new TreeNode<string>("CTO");
        TreeNode<string> cmo = new TreeNode<string>("CMO");

        // Attaching the C-level nodes under the Root
        company.Root.AddChild(cfo);
        company.Root.AddChild(cto);
        company.Root.AddChild(cmo);

        // Attaching Level 2 leaf nodes under each C-level parent
        cfo.AddChild(new TreeNode<string>("Accountant"));
        cto.AddChild(new TreeNode<string>("Developer"));
        cto.AddChild(new TreeNode<string>("UX Designer"));
        cmo.AddChild(new TreeNode<string>("Social Media Manager"));

        // Starting recursive traversal from the Root node
        PrintTree(company.Root);
    }

    // Traverses the tree depth-first using recursion, increasing indentation per level
    static void PrintTree<T>(TreeNode<T> node, string indent = " ")
    {
        // Step 1: Process the current node (this is traversal; the 3 traversal orders will be covered in Binary Trees later)
        Console.WriteLine($"{indent}{node.Value}");

        // Step 2: Recurse into every child subtree (when Children is empty on a leaf, the loop finishes = Base Case)
        foreach (TreeNode<T> child in node.Children)
        {
            PrintTree(child, indent + "   ");
        }
    }
}