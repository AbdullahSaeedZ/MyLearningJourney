using System;
using System.Collections.Generic;

namespace _6__Postorder_Tree_Traversal
{
    public class BinaryTreeNode<T>
    {
        public T Value { get; set; }
        public BinaryTreeNode<T> Left { get; set; }
        public BinaryTreeNode<T> Right { get; set; }

        public BinaryTreeNode(T value)
        {
            Value = value;
            Left = null;
            Right = null;
        }
    }

    public class BinaryTree<T>
    {
        public BinaryTreeNode<T> Root { get; private set; }

        public BinaryTree()
        {
            Root = null;
        }

        public void Insert(T value)
        {
            BinaryTreeNode<T> newNode = new BinaryTreeNode<T>(value);

            if (Root == null)
            {
                Root = newNode;
                return;
            }

            Queue<BinaryTreeNode<T>> queue = new Queue<BinaryTreeNode<T>>();
            queue.Enqueue(Root);

            while (queue.Count > 0)
            {
                BinaryTreeNode<T> currentNode = queue.Dequeue();

                if (currentNode.Left == null)
                {
                    currentNode.Left = newNode;
                    break;
                }
                else
                {
                    queue.Enqueue(currentNode.Left);
                }

                if (currentNode.Right == null)
                {
                    currentNode.Right = newNode;
                    break;
                }
                else
                {
                    queue.Enqueue(currentNode.Right);
                }
            }
        }

        public void PreOrderTraversal()
        {
            PreOrderTraversal(Root);
            Console.WriteLine();
        }

        private void PreOrderTraversal(BinaryTreeNode<T> node)
        {
            if (node == null) return;

            Console.Write(node.Value + " ");
            PreOrderTraversal(node.Left);
            PreOrderTraversal(node.Right);
        }

        public void PostOrderTraversal()
        {
            PostOrderTraversal(Root);
            Console.WriteLine();
        }

        // TASK: Implement Post-Order Traversal (Left -> Right -> Root)
        private void PostOrderTraversal(BinaryTreeNode<T> node)
        {
            // Left subtree, right subtree, root node
            // this is how deleting dirs with dirs inside
            // we traverse children (subdirs) to delete them then delete the parent dir
            
            if (node == null)
                return;

            PostOrderTraversal(node.Left);
            
            PostOrderTraversal(node.Right);
            Console.Write(node.Value + " ");
        }
        /*
                    5 
                 /     \
               3        [8] 
             /   \      /   \
            1     4    6     9  
         
        Expected Output:

        Values to be inserted: 5, 3, 8, 1, 4, 6, 9


        Pre-Order Traversal:
        5 3 1 4 8 6 9

        Post-Order Traversal:
        1 4 3 6 9 8 5
        */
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

            Console.WriteLine("\nPre-Order Traversal:");
            binaryTree.PreOrderTraversal();

            Console.WriteLine("\nPost-Order Traversal:");
            binaryTree.PostOrderTraversal();

            Console.ReadKey();
        }
    }
}