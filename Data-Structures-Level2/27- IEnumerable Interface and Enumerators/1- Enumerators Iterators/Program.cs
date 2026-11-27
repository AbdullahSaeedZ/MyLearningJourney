/*
================================================================================
IEnumerable & IEnumerator — How `foreach` Actually Works Under the Hood
================================================================================

1. THE PROBLEM (HOW CAN YOU ITERATE OVER A CLASS? THIS IS NOT AN ARRAY!):
- You create a normal class (`Integers`) holding a private `int[] _values`.
- Now ask yourself: **How can `foreach` iterate over a class? This is not an array!**
- `foreach` has no clue what fields exist inside your class or where the data is.
  If you try `foreach (int n in numbers)`, the compiler rejects it immediately.


2. CORE IDEA (THE TWO CONTRACTS THAT MAKE ANY CLASS ITERABLE):
- To let `foreach` walk through your class, C# splits the job into **two interfaces**:

  1. **`IEnumerable` (The Collection):**
     * Has ONE job: expose `GetEnumerator()` to hand `foreach` a fresh cursor.
 
  2. **`IEnumerator` (The Cursor / State Machine):**
     * Tracks where we are inside the class using 3 members:
       - `MoveNext()`: Moves to the next element (returns `true` if found, `false` at the end).
       - `Current`: Gets the element at the current position.
       - `Reset()`: Moves the cursor back to `-1` (before the first element).


3. HOW `foreach` USES THEM (STEP-BY-STEP FLOW):

   Your Code:                            What the Compiler Actually Runs:
   ────────────────────────────────      ──────────────────────────────────────────
   foreach (int n in numbers1)           IEnumerator cursor = numbers1.GetEnumerator();
   {                                     while (cursor.MoveNext())
       Console.WriteLine(n);             {
   }                                         int n = (int)cursor.Current;
                                             Console.WriteLine(n);
                                         }

   Cursor Movement Across `_values = [ 1, 2, 3 ]`:
   Start (index = -1) ──MoveNext()──► index = 0 (Current = 1)
                      ──MoveNext()──► index = 1 (Current = 2)
                      ──MoveNext()──► index = 2 (Current = 3)
                      ──MoveNext()──► index = 3 -> returns false (Loop stops!)


4. `yield return` (LET THE COMPILER BUILD THE STATE MACHINE):
- Writing a nested `Enumerator` class manually takes ~40 lines of code.
- Using **`yield return`** inside `GetEnumerator()` makes the C# compiler 
  generate that exact `IEnumerator` state machine for you automatically.
================================================================================
*/

using System;
using System.Collections;

namespace _1__Enumerators_Iterators;

class Program
{
    // 1. Issue:
    // Creating a class, then trying to iterate over its internal elements using foreach — which won't work!
    class Integers
    {
        private int[] _values;

        public Integers(int n1, int n2, int n3, int n4, int n5)
        {
            _values = new int[] { n1, n2, n3, n4, n5 };
        }
    }

    static void Main(string[] args)
    {
        // 1. Issue:
        Integers numbers = new Integers(1, 2, 3, 4, 5);

        // How can you iterate over a class?! This is not an array!
        // `foreach` doesn't know how to iterate over this class:
        // compiler error:
        // foreach (int number in numbers) { }


        // 2. Solution:
        // That's where enumerators get involved to help us achieve our goal.
        // An enumerator needs 3 things implemented to let us iterate over its elements:
        // Current position, MoveNext() method, and Reset().
        // If we implement those, `foreach` can accept the class and drive the enumerator.
        // For that, we implement `IEnumerable`, which exposes `GetEnumerator()` returning an `IEnumerator`.
        // see the class implementation first!!!!
        IntegersCollection numbers1 = new IntegersCollection(1, 2, 3, 4, 5);

        // Now `foreach` calls GetEnumerator(), which uses the state machine we created:
        foreach (int number in numbers1)
        {
            Console.WriteLine(number);
        }


        // 3. Modern Implementation:
        // see the class implementation first!!!!
        IntegersYield numbers2 = new IntegersYield(1, 2, 3, 4, 5);

        // Now `foreach` calls GetEnumerator(), which uses `yield` and its compiler-generated state machine!
        foreach (int number in numbers2)
        {
            Console.WriteLine(number);
        }
    }
}

// 2. Solution:
// We implement the `IEnumerable` contract: `IEnumerator GetEnumerator()`.
class IntegersCollection : IEnumerable
{
    private int[] _values;

    public IntegersCollection(int n1, int n2, int n3, int n4, int n5)
    {
        _values = new int[] { n1, n2, n3, n4, n5 };
    }

    // This method is called by the `foreach` loop to get the cursor.
    public IEnumerator GetEnumerator()
    {
        return new Enumerator(this); // Uses the state machine we created below
    }

    // Internal state machine that handles forwarding each element to `foreach`.
    private class Enumerator : IEnumerator
    {
        private int _currentIndex = -1;
        private readonly IntegersCollection _integers;

        public Enumerator(IntegersCollection integers)
        {
            _integers = integers;
        }

        // Gets the current element and provides it to the `foreach` body.
        public object Current
        {
            get
            {
                if (_currentIndex == -1)
                    throw new InvalidOperationException("Enumeration not started.");

                if (_currentIndex >= _integers._values.Length)
                    throw new InvalidOperationException("Enumeration ended.");

                return _integers._values[_currentIndex];
            }
        }

        // Moves the index to the next element if within bounds.
        public bool MoveNext()
        {
            if (_currentIndex >= _integers._values.Length - 1)
            {
                _currentIndex = _integers._values.Length;
                return false;
            }

            _currentIndex++;
            return true;
        }

        // Resets index to -1 (before the first element) so the next iteration starts at index 0.
        public void Reset()
        {
            _currentIndex = -1;
        }
    }
}

// 3. Modern Implementation:
// By using the `yield` keyword, the compiler generates the entire state machine we created above.
class IntegersYield : IEnumerable
{
    private int[] _values;

    public IntegersYield(int n1, int n2, int n3, int n4, int n5)
    {
        _values = new int[] { n1, n2, n3, n4, n5 };
    }

    // We implement `IEnumerable` and use `yield return` to provide the state machine!
    
    // How `yield return` works under the hood:
    // 1. It does NOT run the loop all at once or return a list.
    // 2. When `foreach` calls `MoveNext()`, execution runs until it hits `yield return value`,
    //    hands `value` to `Current`, and PAUSES—remembering its exact line & loop index.
    // 3. On the next `MoveNext()` call, execution RESUMES right after `yield return` for the next item.
    public IEnumerator GetEnumerator()
    {
        foreach (int value in _values)
        {
            yield return value;
        }
    }
}