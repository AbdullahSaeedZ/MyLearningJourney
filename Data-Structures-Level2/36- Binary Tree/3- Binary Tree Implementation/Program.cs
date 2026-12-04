using System;
using System.Collections.Generic;

/*
================================================================================
 Binary Tree Implementation — Level-Order Insertion & Visual Printing
================================================================================

1. THE PROBLEM (HOW DO YOU INSERT INTO AN UNORDERED BINARY TREE?):
- In a Binary Search Tree (BST), values guide you: smaller goes Left, larger
  goes Right.
- Now ask yourself: In a plain Binary Tree where values have NO sorting rule,
  if you call tree.Insert(10), where should the new node go?
- If you always attach to Left, you create a degenerate linked list (O(n)).
- Solution: Level-Order Insertion (Breadth-First). Fill the tree level by
  level, strictly from Left to Right, using a FIFO Queue—guaranteeing a
  Complete Binary Tree shape!


2. CORE IDEA & INTERNALS:
- BinaryTreeNode<T>:
  - Holds Value, Left reference, and Right reference (initialized to null).
- Level-Order Insertion via Queue<BinaryTreeNode<T>>:
  - A Queue processes nodes in First-In, First-Out (FIFO) order.
  - Step 1: Enqueue Root.
  - Step 2: Dequeue the front node (current).
  - Step 3: Check current.Left — if null, attach newNode here and stop.
            Otherwise, enqueue current.Left so its children get checked later.
  - Step 4: Check current.Right — if null, attach newNode here and stop.
            Otherwise, enqueue current.Right so its children get checked later.
  - Repeat until an empty slot is found.

  Trace for inserting: 5, 3, 8, 1, 4, 6, 9
  Level 0:            [ 5 ]
                     /     \
  Level 1:        [ 3 ]   [ 8 ]
                 /   \     /   \
  Level 2:    [ 1 ] [ 4 ] [ 6 ] [ 9 ]

- Visual PrintTree (Reverse In-Order: Right -> Root -> Left):
  - Consoles print top-to-bottom, not left-to-right.
  - By printing the RIGHT subtree first (with extra indentation), then the
    CURRENT node, then the LEFT subtree, the tree renders rotated 90 degrees
    counter-clockwise on your screen:

                    9
          8
                    6
5
                    4
          3
                    1


3. WHEN NOT TO USE THIS:
- Do NOT use a plain level-order Binary Tree when you need fast value lookups
  (Contains / Find). Because values are not sorted, searching still scans
  every node — O(n). Use a BST or SortedSet<T> for fast searching.
================================================================================
*/

namespace BinaryTreeImplementation
{
    public class BinaryTreeNode<T>
    {
        // TASK 1: Define the node properties and constructor.
        // Hint: Each node needs a generic Value, a reference to its Left child node,
        //       and a reference to its Right child node. Initialize both child
        //       references to null inside the constructor.
        public T Value { get; set; }
        public BinaryTreeNode<T> Left { get; set; }        
        public BinaryTreeNode<T> Right { get; set; }

        public BinaryTreeNode(T value)
        {
            Value = value;
        }
    }

    public class BinaryTree<T>
    {
        public BinaryTreeNode<T> Root { get; private set; }


        // TASK 2: Implement Level-Order Insertion.
        public void Insert(T value)
        {
            // Hint 1: Wrap value in a new BinaryTreeNode<T>. If Root is null,
            //         assign it to Root and exit immediately.
            // Hint 2: Create a Queue<BinaryTreeNode<T>> and enqueue Root to start
            //         scanning level by level from top to bottom.
            // Hint 3: Loop while the queue is not empty: dequeue the front node,
            //         check its Left slot first (attach and break if null, otherwise
            //         enqueue Left), then check its Right slot second (attach and
            //         break if null, otherwise enqueue Right).

            if (Root == null)
            {
                Root = new BinaryTreeNode<T>(value);
                return;
            }

            Queue<BinaryTreeNode<T>> queue = new Queue<BinaryTreeNode<T>>();
            queue.Enqueue(Root); // inserting the root as a starting current node below
            while (queue.Count > 0)
            {
                BinaryTreeNode<T> currentNode = queue.Dequeue();
                
                // we start filling the level from left to right
                // if both are already filled, we enqueue them to tackle them one by one from left to right
                if (currentNode.Left == null)
                {
                    currentNode.Left = new BinaryTreeNode<T>(value);
                    break;
                }
                else
                {
                    // first enqueued so that it is first checked when level is already filled 
                    queue.Enqueue(currentNode.Left);
                }
                
                if (currentNode.Right == null)
                {
                    currentNode.Right = new BinaryTreeNode<T>(value);
                    break;
                }
                else
                {
                    queue.Enqueue(currentNode.Right);
                }
                
            }

        }

        public void PrintTree()
        {
            PrintTree(Root, 0);
        }

        // TASK 3: Implement Recursive Rotated Tree Printing.
        private void PrintTree(BinaryTreeNode<T> root, int space)
        {
            // Hint 1: Define a constant spacing step (e.g., 10 spaces per level)
            //         and handle the base case when root is null.
            // Hint 2: Increase space by your spacing step, then recur on the
            //         Right subtree first so deeper right nodes print at the top.
            // Hint 3: Print a blank line, loop from your step size up to space to
            //         indent with spaces, print root.Value, and finally recur on
            //         the Left subtree.
            if (root == null)
            {
                return;
            }

            int spacing = 10;
            space += spacing;
            
            PrintTree(root.Right, space);
            
            Console.Write($"{new string(' ', space - spacing)}"); // to cut initial spacing
            Console.WriteLine(root.Value);            

            PrintTree(root.Left, space);

        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BinaryTree<int> binaryTree = new BinaryTree<int>();
            Console.WriteLine("Values to be inserted: 5, 3, 8, 1, 4, 6, 9\n");

            binaryTree.Insert(5);
            binaryTree.Insert(3);
            binaryTree.Insert(8);
            binaryTree.Insert(1);
            binaryTree.Insert(4);
            binaryTree.Insert(6);
            binaryTree.Insert(9);

            binaryTree.PrintTree();

        }
    }
}