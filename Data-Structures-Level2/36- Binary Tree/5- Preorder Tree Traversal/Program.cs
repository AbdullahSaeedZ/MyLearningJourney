using System;
using System.Collections.Generic;

namespace _5__Preorder_Tree_Traversal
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

        // TASK: Implement Pre-Order Traversal (Root -> Left -> Right)
        private void PreOrderTraversal(BinaryTreeNode<T> node)
        {
            if (node == null) return;

            Console.Write(node.Value + " ");
            PreOrderTraversal(node.Left);

            
            PreOrderTraversal(node.Right);
        }
        /*
            Expected Output:

            Values to be inserted: 5, 3, 8, 1, 4, 6, 9


                           9
                   8
                           6
            5
                           4
                   3
                           1

            Pre-Order Traversal:
            5 3 1 4 8 6 9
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

            Console.ReadKey();
        }
    }
}