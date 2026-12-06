namespace _5__Min_Heap___Extract_Delete_and_HeapifyDown_Operations;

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


    public int ExtractMin()
    {
        int root = heap[0];

        // we move last element to the root, then we heapify it down to maintain min-heap property
        heap[0] = heap[heap.Count - 1];
        heap.RemoveAt(heap.Count - 1);

        HeapifyDown();
        return root;
    }

   
    /*
     * ExtractMin + HeapifyDown (Complete Binary Tree -> Flat Array):
     *
     * Step 1: ExtractMin removes [0] (2) and moves the last leaf [5] (10) to [0]:
     *
     *       [0] 10         Level 0  <-- Violates Min-Heap (10 > 3 and 10 > 4)
     *      /      \
     *   [1] 3    [2] 4     Level 1
     *   /   \
     * [3]5 [4]6            Level 2  (Last slot [5] was removed)
     *
     * Index mapping:  [ 10,  3,  4,  5,  6 ]
     *                    0   1   2   3   4
     *
     * Children formulas from index i:
     *   - Left child  = 2 * i + 1
     *   - Right child = 2 * i + 2
     *
     * HeapifyDown trace starting at [0] = 10:
     *   1. At [0] (10): Left = [1] (3), Right = [2] (4).
     *      Smaller child is [1] (3). Since 10 > 3 -> Swap [0] and [1] -> [0] = 3, [1] = 10.
     *   2. At [1] (10): Left = [3] (5), Right = [4] (6).
     *      Smaller child is [3] (5). Since 10 > 5 -> Swap [1] and [3] -> [1] = 5, [3] = 10.
     *   3. At [3] (10): Left = [7] (out of bounds) -> No children -> Stop.
     *
     * Final restored Min-Heap: [ 3,  5,  4, 10,  6 ]
     */
    private void HeapifyDown()
    {
        // we start by assuming the root is the smallest,
        // then we compare to its children, if we find any node smaller, then we update the smallest variable and swap places of nodes 
        int index = 0; // the one moved to root
        while (true)
        {
            int rightChild = index * 2 + 1;
            int leftChild = index * 2 + 2;
            int smallest = index;

            if (leftChild < heap.Count && heap[smallest] > heap[leftChild])
                smallest = leftChild;

            if (rightChild < heap.Count && heap[smallest] > heap[rightChild])
                smallest = rightChild;

            // if after the comparisons, index (which is 0) is same as smallest then
            // it means property is met and no changes needed
            if (index == smallest)
                break;
            
            // swapping to move down
            (heap[index], heap[smallest])= (heap[smallest], heap[index]);
            index = smallest;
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

        
        Console.WriteLine("\nheap after extraction:");
        Console.WriteLine($"Min element extracted: {minHeap.ExtractMin()}");
        minHeap.DisplayHeap();

    }
}