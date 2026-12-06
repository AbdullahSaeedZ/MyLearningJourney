namespace _6__Max_Heap_Full_Implementation;

public class MaxHeap
{
    private List<int> heap = new List<int>();

    // This method inserts a new element into the heap while maintaining the Max-Heap property.
    public void Insert(int value)
    {
       heap.Add(value);
       HeapifyUp();
    }

    // This method restores the heap property by moving the last added element up the heap
// until it's in the correct position for a Max-Heap.
/*
 * Why a List<T> works without node pointers (Complete Binary Tree -> Flat Array):
 *
 *       [0] 10         Level 0
 *      /      \
 *   [1] 6    [2] 5     Level 1
 *   /   \    /   \
 * [3]2 [4]4 [5]3 [6]12 <-- _heap.Add(12) lands right here (next bottom-left slot)
 *
 * Index mapping:  [ 10,  6,  5,  2,  4,  3, 12 ]
 *                    0   1   2   3   4   5   6
 *
 * Parent formula: (i - 1) / 2
 *   - Left child  (i = 5): (5 - 1) / 2 = 2  --> parent is [2]
 *   - Right child (i = 6): (6 - 1) / 2 = 2  --> parent is [2] (integer division drops .5)
 *
 * HeapifyUp trace for newly added [6] = 12:
 *   1. Compare [6] (12) with parent (6-1)/2 = [2] (5) -> 12 > 5 -> Swap -> [2] = 12
 *   2. Compare [2] (12) with parent (2-1)/2 = [0] (10) -> 12 > 10 -> Swap -> [0] = 12
 *   3. Reached index 0 (root) -> Stop. Max-Heap property restored.
 */
    private void HeapifyUp()
    {
        // Last added element is at the end of the list
        int index = heap.Count - 1;

        // Compare it to its parent and bubble up so the largest element reaches the root
        while (index > 0)
        {
            // If the current element is less than or equal to its parent,
            // the Max-Heap property is satisfied, so we can stop
            if (heap[index] <= heap[(index - 1) / 2])
                break;

            // Otherwise, swap with the parent using tuple swapping
            (heap[index], heap[(index - 1) / 2]) = (heap[(index - 1) / 2], heap[index]);

            // Move up the tree to the parent's index
            index = (index - 1) / 2;
        }
    }

    // Peek the max element without removing it
    public int Peek()
    {
        if (heap.Count == 0)
        {
            throw new InvalidOperationException("Heap is empty.");
        }

        return heap[0]; // The largest element is at the root
    }


    public int ExtractMax()
    {
        int root = heap[0];

        // we move last element to the root, then we heapify it down to maintain max-heap property
        heap[0] = heap[heap.Count - 1];
        heap.RemoveAt(heap.Count - 1);

        HeapifyDown();
        return root;
    }

   /*
 * ExtractMax + HeapifyDown (Complete Binary Tree -> Flat Array):
 *
 * Starting Valid Max-Heap: [ 20, 10, 8, 4, 2, 15 ]
 *
 * Step 1: ExtractMax removes [0] (20) and moves the last leaf [5] (15) to [0]:
 *
 *       [0] 15         Level 0  <-- Wait: 15 > 10 and 15 > 8 (already valid here!)
 *      /      \
 *   [1] 10    [2] 8    Level 1
 *   /   \
 * [3]4 [4]2            Level 2  (Last slot [5] was removed)
 *
 * --- Let's use a starting heap where the moved leaf actually sinks: [ 20, 15, 8, 10, 4, 2 ] ---
 *
 * Step 1: ExtractMax removes [0] (20) and moves the last leaf [5] (2) to [0]:
 *
 *       [0] 2          Level 0  <-- Violates Max-Heap (2 < 15 and 2 < 8)
 *      /     \
 *   [1] 15   [2] 8     Level 1
 *   /   \
 * [3]10 [4]4           Level 2  (Last slot [5] was removed)
 *
 * Index mapping:  [ 2, 15,  8, 10,  4 ]
 *                   0   1   2   3   4
 *
 * Children formulas from index i:
 *   - Left child  = 2 * i + 1
 *   - Right child = 2 * i + 2
 *
 * HeapifyDown trace starting at [0] = 2:
 *   1. At [0] (2): Left = [1] (15), Right = [2] (8).
 *      Larger child is [1] (15). Since 2 < 15 -> Swap [0] and [1] -> [0] = 15, [1] = 2.
 *   2. At [1] (2): Left = [3] (10), Right = [4] (4).
 *      Larger child is [3] (10). Since 2 < 10 -> Swap [1] and [3] -> [1] = 10, [3] = 2.
 *   3. At [3] (2): Left = [7] (out of bounds) -> No children -> Stop.
 *
 * Final restored Max-Heap: [ 15, 10,  8,  2,  4 ]
 */
private void HeapifyDown()
{
    int index = 0; // The last leaf moved to the root
    while (true)
    {
        int leftChild = index * 2 + 1;
        int rightChild = index * 2 + 2; 
        int largest = index;

        if (leftChild < heap.Count && heap[largest] < heap[leftChild])
            largest = leftChild;

        if (rightChild < heap.Count && heap[largest] < heap[rightChild])
            largest = rightChild;

        if (index == largest)
            break;

        (heap[index], heap[largest]) = (heap[largest], heap[index]);
        index = largest;
    }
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
        MaxHeap maxHeap = new MaxHeap();

        Console.WriteLine("Inserting elements into the Max-Heap...\n");
        maxHeap.Insert(10);
        maxHeap.Insert(4);
        maxHeap.Insert(15);
        maxHeap.Insert(2);
        maxHeap.Insert(8);

        // Display the heap after insertion
        maxHeap.DisplayHeap();

        Console.WriteLine($"\nPeak: {maxHeap.Peek()}");

        
        Console.WriteLine("\nheap after extraction:");
        Console.WriteLine($"Max element extracted: {maxHeap.ExtractMax()}");
        maxHeap.DisplayHeap();

    }
}