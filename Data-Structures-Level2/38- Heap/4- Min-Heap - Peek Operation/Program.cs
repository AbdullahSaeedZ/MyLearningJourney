namespace _4__Min_Heap___Peek_Operation;


public class MinHeap
{
    private List<int> heap = new List<int>();

    // This method inserts a new element into the heap while maintaining the Min-Heap property.
    public void Insert(int value)
    {
       heap.Add(value);
       HeapifyUp();
    }

    // This method restores the heap property by moving the last added element up the heap
    // until it's in the correct position for a Min-Heap.
    /*
     * Why a List<T> works without node pointers (Complete Binary Tree -> Flat Array):
     *
     *       [0] 2          Level 0
     *      /     \
     *   [1] 3   [2] 4      Level 1
     *   /   \   /   \
     * [3]5 [4]6 [5]10 [6]1 <-- _heap.Add(1) lands right here (next bottom-left slot)
     *
     * Index mapping:  [ 2,  3,  4,  5,  6, 10,  1 ]
     *                   0   1   2   3   4   5   6
     *
     * Parent formula:          (i - 1) / 2
     *   - Left child  (i = 5): (5 - 1) / 2 = 2  --> parent is [2]
     *   - Right child (i = 6): (6 - 1) / 2 = 2  --> parent is [2] (integer division drops .5)
     *
     * HeapifyUp trace for newly added [6] = 1:
     *   1. Compare [6] (1) with parent (6-1)/2 = [2] (4) -> 1 < 4 -> Swap -> [2] = 1
     *   2. Compare [2] (1) with parent (2-1)/2 = [0] (2) -> 1 < 2 -> Swap -> [0] = 1
     *   3. Reached index 0 (root) -> Stop. Min-Heap property restored.
     */
    private void HeapifyUp()
    {
        // last added element will be the last one so:
        int index = heap.Count - 1;

        // then we compare it to the one before it (its parent)
        // so we make sure the min-heap property is maintained, last is largest
        while (index > 0)
        {
             // If the current element is greater than or equal to its parent,
             // the heap property is satisfied, so we can stop
            if (heap[index] >= heap[(index - 1) / 2])
                break;
            
            // otherwise we keep swapping with parent
            (heap[index], heap[(index - 1) / 2]) = (heap[(index - 1) / 2], heap[index]); // this is normal swapping we do, just using tuples, called tuples swapping

            // we move up the tree, through parents
            index = (index - 1) / 2;
        }

    }

    // Peek the minimum element without removing it
    public int Peek()
    {
        if (heap.Count == 0)
        {
            throw new InvalidOperationException("Heap is empty.");
        }

        return heap[0]; // The smallest element is at the root
    }

    
    
    public void DisplayHeap()
    {
        Console.WriteLine("\nHeap Elements: ");
        foreach (int value in heap)
        {
            Console.Write(value + " ");
        }
        Console.WriteLine();
    }
}

public class Program
{
    public static void Main()
    {
        MinHeap minHeap = new MinHeap();

        Console.WriteLine("Inserting elements into the Min-Heap...\n");
        minHeap.Insert(10);
        minHeap.Insert(4);
        minHeap.Insert(15);
        minHeap.Insert(2);
        minHeap.Insert(8);

        // Display the heap after insertion
        minHeap.DisplayHeap();

        Console.WriteLine($"\nPeak: {minHeap.Peek()}");

        Console.ReadKey();

    }
}