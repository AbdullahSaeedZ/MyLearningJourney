/*
================================================================================
IList<T> — Positional Access & Index-Based Manipulation Contract
================================================================================

1. THE PROBLEM (`ICollection<T>` HAS NO CONCEPT OF POSITION OR INDEX):
- With `ICollection<T>`, you can `.Add()`, `.Remove()`, and check `.Count`.
- Now ask yourself: **How do you grab the 3rd item directly (`list[2]`), overwrite 
  an item at index 1, or insert a new item right in the middle at index 0?**
- `ICollection<T>` does not know anything about index positions—you cannot use 
  square brackets `[index]` on it.


2. CORE IDEA (`IList<T>` = `ICollection<T>` + POSITIONAL INDEXING):
- `IList<T>` (in `System.Collections.Generic`) inherits everything from 
  `ICollection<T>` and adds **4 positional members** so you can access, insert, 
  search, and delete elements by exact integer index:

  Inheritance Chain:
  IEnumerable  ──►  IEnumerable<T>  ──►  ICollection<T>  ──►  IList<T>
                                          (Count, Add,         (this[index],
                                           Remove, Clear)       IndexOf, Insert, RemoveAt)

  The 4 New Members Added by `IList<T>`:
  1. `T this[int index] { get; set; }`   -> Indexer: read or overwrite element at `index` (`list[i]`).
  2. `int IndexOf(T item)`               -> Finds the first index of `item` (returns `-1` if not found).
  3. `void Insert(int index, T item)`    -> Inserts `item` at `index` and shifts subsequent items right.
  4. `void RemoveAt(int index)`          -> Deletes the item at `index` and shifts subsequent items left.


3. HOW AN INDEXER WORKS (`public T this[int index]`):
- An **indexer** lets your class behave like an array when someone writes `obj[i]`.
- `this` refers to the current object instance, and `[int index]` is the parameter:
  * Reading: `string x = myList[1];`       ──► calls `get => _items[1];`
  * Writing: `myList[1] = "Docker";`     ──► calls `set => _items[1] = "Docker";`


4. CHOOSING THE RIGHT INTERFACE & BACKING COLLECTION (the internal data structure chosen):
- Use **`IEnumerable<T>`** if you only need read-only forward iteration (`foreach` / LINQ).
- Use **`ICollection<T>`** if you need `.Count`, `.Add()`, and `.Remove()` without caring about index positions.
- Use **`IList<T>`** when **order and exact index positions** matter (`[i]`, `Insert`, `RemoveAt`).
- **Performance Note:** Indexing (`list[i]`) and `Insert`/`RemoveAt` are fast on 
  array-backed collections like `List<T>`, whereas node-based collections like 
  `LinkedList<T>` do **not** implement `IList<T>` because jumping to index `i` requires walking nodes one by one.
================================================================================
*/

using System;
using System.Collections;
using System.Collections.Generic;

namespace IListReference;

public class SimpleList<T> : IList<T>
{
    private List<T> _items = new List<T>();

    // =========================================================================
    // 1. NEW MEMBERS REQUIRED BY `IList<T>` (INDEX-BASED ACCESS)
    // =========================================================================

    // Indexer: allows `simpleList[index]` syntax for reading and overwriting elements
    // it is just a way to allow using brackets by caller and pass that index to the internal data structure, List<T> _items in our case
    public T this[int index]
    {
        get => _items[index];
        set => _items[index] = value;
    }

    // Returns the zero-based index of the first matching item, or -1 if not found
    public int IndexOf(T item) => _items.IndexOf(item);

    // Inserts an item at the exact `index`, shifting existing elements to the right
    public void Insert(int index, T item) => _items.Insert(index, item);

    // Removes the item at the exact `index`, shifting remaining elements to the left
    public void RemoveAt(int index) => _items.RemoveAt(index);


    // =========================================================================
    // 2. INHERITED FROM `ICollection<T>` (SIZE & VALUE-BASED MUTATION)
    // =========================================================================
    public int Count => _items.Count;
    public bool IsReadOnly => false;

    public void Add(T item) => _items.Add(item);
    public void Clear() => _items.Clear();
    public bool Contains(T item) => _items.Contains(item);
    public void CopyTo(T[] array, int arrayIndex) => _items.CopyTo(array, arrayIndex);
    public bool Remove(T item) => _items.Remove(item);


    // =========================================================================
    // 3. INHERITED FROM `IEnumerable<T>` & `IEnumerable` (ITERATION)
    // =========================================================================
    public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => _items.GetEnumerator();
}

class Program
{
    static void Main()
    {
        // Programming against the `IList<string>` interface contract:
        IList<string> stack = new SimpleList<string> { "C#", "SQL", "Docker" };

        // 1. Indexer (`this[int index]`): Read and overwrite by position
        Console.WriteLine($"Index 1 before: {stack[1]}"); // SQL
        stack[1] = "PostgreSQL";
        Console.WriteLine($"Index 1 after : {stack[1]}"); // PostgreSQL

        // 2. `Insert(index, item)`: Insert at position 0 (shifts others right)
        stack.Insert(0, "Linux"); // Order: Linux, C#, PostgreSQL, Docker

        // 3. `IndexOf(item)`: Find position of an element
        int dockerPos = stack.IndexOf("Docker");
        Console.WriteLine($"Docker is at index: {dockerPos}"); // 3

        // 4. `RemoveAt(index)`: Delete element at index 2 ("PostgreSQL")
        stack.RemoveAt(2);

        Console.Write("Final items: ");
        foreach (string item in stack)
        {
            Console.Write($"{item} "); // Linux C# Docker
        }
        Console.WriteLine();
    }
}