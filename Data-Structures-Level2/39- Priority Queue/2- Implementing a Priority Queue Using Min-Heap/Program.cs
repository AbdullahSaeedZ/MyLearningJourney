namespace _2__Implementing_a_Priority_Queue_Using_Min_Heap;

// a min-heap structure
public class PriorityQueue
{
    // using a value tuple for demo
    private List<(string name, int priority)> heap = new List<(string name, int priority)>();

    public void Insert(string name, int priority)
    {
       heap.Add( (name,  priority));
       HeapifyUp();
    }

    private void HeapifyUp()
    {
        int index = heap.Count - 1;

        while (index > 0)
        {
            if (heap[index].priority >= heap[(index - 1) / 2].priority)
                break;
            
            (heap[index], heap[(index - 1) / 2]) = (heap[(index - 1) / 2], heap[index]); 

            index = (index - 1) / 2;
        }

    }

    public string Peek()
    {
        return (heap.Count == 0) ?  "queue is empty" : $"Name: {heap[0].name}, Priority: {heap[0].priority}"; // The smallest element is at the root
    }


    public (string name, int priority) ExtractHighestPriority()
    {
        (string name, int priority) root = heap[0];

        heap[0] = heap[heap.Count - 1];
        heap.RemoveAt(heap.Count - 1);

        HeapifyDown();
        return root;
    }

   
    private void HeapifyDown()
    {
        int index = 0; 
        while (true)
        {
            int rightChild = index * 2 + 1;
            int leftChild = index * 2 + 2;
            int smallest = index;

            if (leftChild < heap.Count && heap[smallest].priority > heap[leftChild].priority)
                smallest = leftChild;

            if (rightChild < heap.Count && heap[smallest].priority > heap[rightChild].priority)
                smallest = rightChild;
           
            if (index == smallest)
                break;
            
            (heap[index], heap[smallest])= (heap[smallest], heap[index]);
            index = smallest;
        }

    }


    public void DisplayQueue()
    {
        Console.WriteLine("\nQueue Tasks: ");
        foreach ((string name, int priority) element in heap)
        {
            Console.WriteLine($"Name: {element.name}, Priority: {element.priority}");
        }
    }
}

public class Program
{
    public static void Main()
    {
        PriorityQueue priorityTasks = new PriorityQueue();

        Console.WriteLine("Inserting Tasks into the Queue...\n");
        priorityTasks.Insert("Task1", 3);
        priorityTasks.Insert("Task2", 2);
        priorityTasks.Insert("Task3", 1);
        priorityTasks.Insert("Task4", 4);

        // Display the queue after insertion
        priorityTasks.DisplayQueue();

        Console.WriteLine($"\nHighest Task Peak: {priorityTasks.Peek()}");

        
        Console.WriteLine("\nTasks after extraction:");
        Console.WriteLine($"Highest Priority Task extracted: {priorityTasks.ExtractHighestPriority()}");
        priorityTasks.DisplayQueue();

    }
}