/*
================================================================================
ICollection<T> — The Size & Mutation Contract (Beyond Read-Only Iteration)
================================================================================

1. THE PROBLEM (`IEnumerable<T>` CAN ONLY READ—YOU CANNOT ADD, REMOVE, OR COUNT):
- You have a custom collection implementing `IEnumerable<T>`. Great—now `foreach` 
  works.
- Now ask yourself: **How do you add an item, remove an item, check if an item 
  exists, or ask how many items are inside without looping through the whole 
  collection?**
- `IEnumerable<T>` has ZERO mutation methods and NO `.Count` property—calling 
  LINQ's `.Count()` on a plain `IEnumerable<T>` forces an **O(N)** full scan!


2. CORE IDEA (`ICollection<T>` = `IEnumerable<T>` + SIZE + MUTATION CONTRACT):
- `ICollection<T>` inherits from `IEnumerable<T>` (which inherits from `IEnumerable`) 
  and forces any implementing class to provide **7 contract members**:

  Inheritance Chain:
  IEnumerable  ──►  IEnumerable<T>  ──►  ICollection<T>
  (non-generic)     (generic loop)       (Count, IsReadOnly, Add, Remove, Contains, Clear, CopyTo)

  Required Members in the `ICollection<T>` Contract:
  1. `int Count { get; }`                     -> Returns total items in O(1).
  2. `bool IsReadOnly { get; }`               -> Reports whether Add/Remove/Clear are allowed.
  3. `void Add(T item)`                       -> Inserts an item into the collection.
  4. `bool Remove(T item)`                    -> Removes first matching item (true if removed).
  5. `bool Contains(T item)`                  -> Checks if an item exists in the collection.
  6. `void Clear()`                           -> Removes all items (resets Count to 0).
  7. `void CopyTo(T[] array, int arrayIndex)` -> Copies elements into a target `T[]` starting at `arrayIndex`.
  + Inherited from `IEnumerable<T>` / `IEnumerable`:
  8. `IEnumerator<T> GetEnumerator()`         -> Generic cursor for `foreach` & LINQ.
  9. `IEnumerator IEnumerable.GetEnumerator()`-> Explicit non-generic fallback required by inheritance.


3. WHY YOUR TASK is to use A RAW `T[]` ARRAY INTERNALLY:
- Wrapping a `List<T>` just forwards every call to `List<T>`'s built-in methods.
- Replacing `List<T>` with a raw `T[] _items` array + `int _count` tracker forces 
  you to implement the real mechanics behind `ICollection<T>` yourself:
  * **Capacity vs. Count:** `_items.Length` is total allocated slots; `_count` is 
    how many items are actually stored right now.
  * **Dynamic Resizing on `Add`:** When `_count == _items.Length`, allocate a 
    bigger `T[]` (e.g., `Array.Resize` or `new T[_items.Length * 2]`) and copy.
  * **Shifting Left on `Remove`:** Deleting an element at index `i` leaves a gap—
    you must shift elements `[i + 1 ... _count - 1]` left by 1 and decrement `_count`!
================================================================================
*/

using System;
using System.Collections;
using System.Collections.Generic;

namespace ICollectionPractice;

// =============================================================================
// YOUR TASK: IMPLEMENT `SimpleCollection<T> : ICollection<T>` USING `T[]` INTERNALLY
// =============================================================================

public class SimpleCollection<T> : ICollection<T>
{
    private T[] _items = new T[4]; // initial capacity, length is 4 
    private int _count = 0;

    // 1. REQUIRED BY `ICollection<T>` CONTRACT:
    public int Count => _count;

    // 2. REQUIRED BY `ICollection<T>` CONTRACT:
    // Hint: Can callers add and remove items from this collection?
    public bool IsReadOnly => false;

    // 3. REQUIRED BY `ICollection<T>` CONTRACT:
    // Hint: What happens when the array runs out of free slots?
    public void Add(T item)
    {
        if (_count == _items.Length)
        {
            T[] temp = new T[_items.Length * 2];

            for (int i = 0; i < _items.Length; i++)
            {
                temp[i] = _items[i];
            }

            _items = temp;
            _items[_count] = item;
        }
        else
        {
            _items[_count] = item;
        }
        _count++;
    }

    // 4. REQUIRED BY `ICollection<T>` CONTRACT:
    // Hint: Think about both resetting the counter and avoiding lingering object references in the array.
    public void Clear()
    {
        _items = new T[4];
        _count = 0;
    }

    // 5. REQUIRED BY `ICollection<T>` CONTRACT:
    // Hint: Search only the active slots, and use `EqualityComparer<T>.Default` since `T` is generic.
    public bool Contains(T item)
    {
        for (int i = 0; i < _count; i++)
        {
            if (EqualityComparer<T>.Default.Equals(_items[i], item))
                return true;
        }
        return false;
    }

    // 6. REQUIRED BY `ICollection<T>` CONTRACT:
    // Hint: Guard against null/invalid bounds first, then copy only the active elements into `array`.
    public void CopyTo(T[] array, int arrayIndex)
    {
        if (array == null)
            throw new ArgumentNullException();
        if (arrayIndex < 0)
            throw new ArgumentOutOfRangeException();
        
        for (int i = 0; i < _count ; i++)
        {
            if (arrayIndex < array.Length)
            {
                array[arrayIndex] = _items[i];
                arrayIndex++;
            }
            else
                return;
        }
    }

    // 7. REQUIRED BY `ICollection<T>` CONTRACT:
    // Hint: Arrays cannot leave empty gaps in the middle—what must happen to elements after the deleted index?
    public bool Remove(T item)
    {
        int targetIndex = -1;
        
        // to locate the target
        for (int i = 0; i < _count; i++)
        {
            if (EqualityComparer<T>.Default.Equals(_items[i], item))
            {
                targetIndex = i;
                break;
            }
        }
        
        if (targetIndex == -1) return false;
        
        /*
         Index:   [  0  ]  [  1  ]  [  2  ]  [  3  ]
         _items:  [ "A"   |  "B"   |  "A"   |  "C"  ]
         */
        for (int i = targetIndex; i < _count -1; i++)
        {
            _items[i] = _items[i + 1];
        }

        _items[_count -1] = default; // emptying last slot of array length, cuz we shifted all to left
        --_count;
        return true;
    }

    // 8. REQUIRED BY `IEnumerable<T>` (INHERITED BY `ICollection<T>`):
    // Hint: Yield only the stored elements, not the unused capacity slots.
    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < _count; i++)
        {
            yield return _items[i];
        }
    }

    // 9. REQUIRED BY NON-GENERIC `IEnumerable` (INHERITED BY `IEnumerable<T>`):
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class Program
{
    static void Main()
    {
        // Program against the `ICollection<string>` interface contract!
        ICollection<string> skills = new SimpleCollection<string>();

        skills.Add("C#");
        skills.Add("SQL");
        skills.Add("Linux");
        skills.Add("Docker");
        skills.Add("Git"); // Triggers internal array resize (capacity 4 -> 8)!

        Console.WriteLine($"Count: {skills.Count}");                 // Expected: 5
        Console.WriteLine($"Contains SQL? {skills.Contains("SQL")}"); // Expected: True

        skills.Remove("SQL"); // Shifts "Linux", "Docker", "Git" left!
        Console.WriteLine($"Count after remove: {skills.Count}");    // Expected: 4

        Console.Write("Items: ");
        foreach (string s in skills)
        {
            Console.Write($"{s} "); // Expected: C# Linux Docker Git
        }
        Console.WriteLine();

        string[] target = new string[6];
        skills.CopyTo(target, 1); // Copies into indices 1..4
        Console.WriteLine($"Copied index 2: {target[2]}"); // Expected: Linux

        skills.Clear();
        Console.WriteLine($"Count after clear: {skills.Count}");     // Expected: 0
    }
}