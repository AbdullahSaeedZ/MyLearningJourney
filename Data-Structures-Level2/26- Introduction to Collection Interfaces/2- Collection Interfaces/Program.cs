/*
================================================================================
Collection Interfaces in C# — Contracts, Hierarchy & Architectural Benefits
================================================================================

1. THE PROBLEM (WHY CONCRETE COLLECTION TYPES LOCK IN YOUR CODE):
- Earlier, we saw how concrete data structures (`List<T>`, `HashSet<T>`, `Queue<T>`, 
  `Stack<T>`, `LinkedList<T>`, `Dictionary<TKey, TValue>`) each manage groups of 
  objects dynamically with different internal layouts.
  
- If you write methods tied directly to a concrete class—such as 
  `void PrintReport(List<string> items)`—you cannot pass a `string[]`, a 
  `HashSet<string>`, or a `LinkedList<string>` without rewriting the method or 
  copying the data.


2. CORE IDEA (COLLECTION INTERFACES AS CAPABILITY CONTRACTS):
- **Collection Interfaces** are behavioral **contracts** living in two .NET 
  namespaces:
  * `System.Collections` (Legacy non-generic: `IEnumerable`, `ICollection`, 
    `IList`, `IDictionary` — operates on `object`, causing boxing/unboxing).
    
  * `System.Collections.Generic` (Modern generic: `IEnumerable<T>`, `ICollection<T>`, 
    `IList<T>`, `IDictionary<TKey, TValue>`, `ISet<T>` — compile-time type-safe).
    
- Each interface defines a specific set of operations (methods and properties) 
  that a collection promises to support, letting you write one method that works 
  across many different underlying data structures to enforce **unified behavior** across 
   different data structures.


3. THE 5 KEY COLLECTION INTERFACES (INHERITANCE LADDER & CONCRETE EXAMPLES):
   *(Note: Lower-tier collections implement everything above them; the examples 
   below show the highest/most specific interface each data structure implements.)*

                     ┌──────────────────────────────────────┐
                     │            IEnumerable<T>            │
                     │                                      │
                     │  Contract: GetEnumerator() (`foreach`│
                     │            & LINQ queries)           │
                     │                                      │
                     │  Example:  Queue<T> / Stack<T>       │
                     │            (implements this directly │
                     │             without ICollection<T>)  │
                     └──────────────────▲───────────────────┘
                                        │ inherits
                     ┌──────────────────┴───────────────────┐
                     │            ICollection<T>            │
                     │                                      │
                     │  Contract: Count, Add, Remove,       │
                     │            Contains, Clear           │
                     │                                      │
                     │  Example:  LinkedList<T>             │
                     │            (implements this without  │
                     │             IList<T> indexing)       │
                     └──────▲───────────▲───────────▲───────┘
                            │           │           │ inherits
              ┌─────────────┘           │           └─────────────┐
┌─────────────┴────────────┐ ┌──────────┴──────────┐ ┌────────────┴──────────────┐
│         IList<T>         │ │       ISet<T>       │ │  IDictionary<TKey, TVal>  │
│                          │ │                     │ │                           │
│  Contract: this[index],  │ │  Contract: Unique   │ │  Contract: this[key],     │
│            Insert,       │ │            items,   │ │            Keys, Values,  │
│            RemoveAt      │ │            UnionWith│ │            TryGetValue    │
│                          │ │                     │ │                           │
│  Example:  List<T> / T[] │ │  Example:  HashSet<T>││  Example: Dictionary<K,V> │
└──────────────────────────┘ └─────────────────────┘ └───────────────────────────┘

   1- `IEnumerable` & `IEnumerable<T>` (The Base Iterator Contract):
      * Exposes `GetEnumerator()`, enabling simple forward-only iteration via 
        `foreach` and unlocking all LINQ extension methods since LINQ needs iterations to operate.
        
   2- `ICollection` & `ICollection<T>` (Sized & Mutatable Collection):
      * Extends `IEnumerable<T>` with `.Count`, `.Add(T)`, `.Remove(T)`, 
        `.Contains(T)`, and `.Clear()`.
        
   3- `IList` & `IList<T>` (Positional / Index-Based Collection):
      * Extends `ICollection<T>` with integer index access (`list[i]`), 
        `.IndexOf(T)`, `.Insert(i, T)`, and `.RemoveAt(i)`.
        
   4- `ISet<T>` (Unique-Element Set Abstraction — Generic Only):
      * Extends `ICollection<T>` to guarantee **no duplicate elements**, adding 
        mathematical set operations (`UnionWith`, `IntersectWith`, `ExceptWith`).
        
   5- `IDictionary` & `IDictionary<TKey, TValue>` (Key-Value Associative Map):
      * Extends `ICollection<KeyValuePair<TKey, TValue>>` to manage key/value pairs 
        for fast key-based lookups (`dict[key]`, `.TryGetValue`, `.Keys`, `.Values`).


4. THE 4 ARCHITECTURAL BENEFITS OF PROGRAMMING AGAINST INTERFACES:
   1- **Abstraction:** Hides internal storage mechanics (whether data lives in a 
      contiguous array, hash buckets, or linked nodes) behind a uniform contract.
      
   2- **Flexibility:** Lets you swap concrete implementations later (e.g., changing 
      `List<T>` to `HashSet<T>` or `LinkedList<T>`) without breaking consuming code.
      
   3- **Interoperability:** Allows collections to pass cleanly between independent 
      methods, classes, and layers, maximizing modularity and code reuse.
      
   4- **Type Safety:** Generic interfaces (`ICollection<T>`, `IList<T>`) enforce at 
      compile time that only elements of type `T` enter the collection—eliminating 
      runtime casting errors and value-type boxing.
================================================================================
*/

using System;
using System.Collections.Generic;

namespace CollectionInterfacesReference;

class Program
{
    // 1. Accepts IEnumerable<T>: works with Array, List<T>, HashSet<T>, LinkedList<T>, Queue<T>...
    static void PrintAll<T>(string label, IEnumerable<T> items)
    {
        Console.Write($"{label}: ");
        foreach (T item in items)
        {
            Console.Write($"{item} ");
        }
        Console.WriteLine();
    }

    // 2. Accepts ICollection<T>: guarantees .Count and .Add() across List<T>, HashSet<T>, LinkedList<T>
    static void AddIfMissing<T>(ICollection<T> collection, T item)
    {
        if (!collection.Contains(item))
        {
            collection.Add(item);
        }
        Console.WriteLine($"Count after check: {collection.Count}");
    }

    // 3. Accepts IList<T>: guarantees positional indexing [i] and .Insert()
    static void ReplaceFirst<T>(IList<T> sequence, T newValue)
    {
        if (sequence.Count > 0)
        {
            sequence[0] = newValue;
        }
    }

    static void Main()
    {
        // Different concrete implementations:
        string[] arrayData = { "C#", "SQL", "Linux" };
        List<string> listData = new List<string> { "C#", "SQL" };
        HashSet<string> setData = new HashSet<string> { "C#", "SQL", "C#" }; // Deduplicated!

        // Interoperability: One method consumes ALL three concrete types via IEnumerable<T>
        PrintAll("Array", arrayData);
        PrintAll("List ", listData);
        PrintAll("Set  ", setData);

        // Flexibility: Same helper mutates both a List<T> and a HashSet<T> via ICollection<T>
        AddIfMissing(listData, "Docker"); // Count: 3
        AddIfMissing(setData, "Docker");  // Count: 3

        // Positional access via IList<T> (works on both List<T> and T[])
        ReplaceFirst(listData, ".NET");
        ReplaceFirst(arrayData, ".NET");
        PrintAll("Updated List ", listData);
        PrintAll("Updated Array", arrayData);
    }
}