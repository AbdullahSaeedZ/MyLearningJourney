/*
================================================================================
ISet<T> — Uniqueness Guarantee & Mathematical Set Operations Contract
================================================================================

1. THE PROBLEM (`ICollection<T>` & `IList<T>` BLINDLY ACCEPT DUPLICATES):
- With `ICollection<T>` or `IList<T>`, calling `.Add("C#")` twice stores `"C#"` twice.
- Now ask yourself: **How do you enforce that every element stays strictly unique, 
  and how do you combine, intersect, or subtract two collections using set math 
  without writing nested loops everywhere?**
- `ICollection<T>.Add(T)` returns `void`—it cannot even tell you whether the item 
  was actually added or ignored as a duplicate!


2. CORE IDEA (`ISet<T>` = `ICollection<T>` + STRICT UNIQUENESS + SET ALGEBRA):
- `ISet<T>` (in `System.Collections.Generic` — generic only, no legacy non-generic 
  version exists) inherits from `ICollection<T>` and adds **10 set-specific members**:

  Inheritance Chain:
  IEnumerable  ──►  IEnumerable<T>  ──►  ICollection<T>  ──►  ISet<T>
                                          (Count, Remove,      (new bool Add(T),
                                           Contains, Clear)     UnionWith, IntersectWith,
                                                                ExceptWith, Overlaps...)

  Key Members Added by `ISet<T>`:
  1. `new bool Add(T item)`                           -> Hides `ICollection<T>.Add(T)` to return `true` if added, 
                                                       or `false` if `item` was already in the set (no duplicates!).
  2. `void UnionWith(IEnumerable<T> other)`           -> Adds all unique elements from `other` into this set ($A \cup B$).
  3. `void IntersectWith(IEnumerable<T> other)`       -> Keeps ONLY elements present in BOTH sets ($A \cap B$).
  4. `void ExceptWith(IEnumerable<T> other)`          -> Removes all elements found in `other` ($A \setminus B$).
  5. `void SymmetricExceptWith(IEnumerable<T> other)` -> Keeps elements in EITHER set, but NOT both ($A \triangle B$).
  6. Comparison Checks (return `bool`):
     * `IsSubsetOf(other)` / `IsProperSubsetOf(other)`
     * `IsSupersetOf(other)` / `IsProperSupersetOf(other)`
     * `Overlaps(other)` (true if at least 1 common element exists)
     * `SetEquals(other)` (true if both contain the exact same unique elements)


3. BUILT-IN .NET IMPLEMENTATIONS & NOTE ON `SimpleSet<T>`:
- Built-in classes implementing `ISet<T>`:
  * `HashSet<T>`   -> Hash-bucket backed ($O(1)$ average lookup/insert, unordered).
  * `SortedSet<T>` -> Red-Black tree backed ($O(\log n)$ lookup/insert, keeps items sorted).
- **Note on `SimpleSet<T>` below:** Just like `SimpleDictionary`, it wraps a `List<T>` 
  and checks `!_list.Contains(item)` before inserting so you can see the exact 
  interface rules cleanly.
================================================================================
*/

using System;
using System.Collections;
using System.Collections.Generic;

namespace SimpleSetDemo
{
    public class SimpleSet<T> : ISet<T>
    {
        private List<T> _list = new List<T>();

        // =====================================================================
        // 1. NEW MEMBERS REQUIRED BY `ISet<T>` (UNIQUENESS & SET OPERATIONS)
        // =====================================================================

        // Returns `true` if added; returns `false` and ignores if duplicate exists!
        public new bool Add(T item)
        {
            if (_list.Contains(item))
            {
                return false;
            }
            _list.Add(item);
            return true;
        }

        // Explicit `ICollection<T>.Add(T)` forwards to `ISet<T>.Add(T)`
        void ICollection<T>.Add(T item) => Add(item);

        // Union (A ∪ B): Adds all unique items from `other` into this set
        public void UnionWith(IEnumerable<T> other)
        {
            foreach (T item in other)
            {
                Add(item); // Automatically skips duplicates
            }
        }

        // Intersection (A ∩ B): Keeps only items that also exist in `other`
        public void IntersectWith(IEnumerable<T> other)
        {
            var otherSet = new HashSet<T>(other);
            _list.RemoveAll(item => !otherSet.Contains(item));
        }

        // Difference (A \ B): Removes any item that exists in `other`
        public void ExceptWith(IEnumerable<T> other)
        {
            foreach (T item in other)
            {
                _list.Remove(item);
            }
        }

        // Symmetric Difference (A △ B): Items in one set or the other, NOT both
        public void SymmetricExceptWith(IEnumerable<T> other)
        {
            foreach (T item in new HashSet<T>(other))
            {
                if (!_list.Remove(item))
                {
                    _list.Add(item);
                }
            }
        }

        public bool Overlaps(IEnumerable<T> other)
        {
            foreach (T item in other)
            {
                if (_list.Contains(item)) return true;
            }
            return false;
        }

        public bool SetEquals(IEnumerable<T> other)
        {
            var otherSet = new HashSet<T>(other);
            return _list.Count == otherSet.Count && IsSupersetOf(otherSet);
        }

        public bool IsSubsetOf(IEnumerable<T> other)
        {
            var otherSet = new HashSet<T>(other);
            foreach (T item in _list)
            {
                if (!otherSet.Contains(item)) return false;
            }
            return true;
        }

        public bool IsSupersetOf(IEnumerable<T> other)
        {
            foreach (T item in other)
            {
                if (!_list.Contains(item)) return false;
            }
            return true;
        }

        public bool IsProperSubsetOf(IEnumerable<T> other)
        {
            var otherSet = new HashSet<T>(other);
            return _list.Count < otherSet.Count && IsSubsetOf(otherSet);
        }

        public bool IsProperSupersetOf(IEnumerable<T> other)
        {
            var otherSet = new HashSet<T>(other);
            return _list.Count > otherSet.Count && IsSupersetOf(otherSet);
        }


        // =====================================================================
        // 2. INHERITED FROM `ICollection<T>` & `IEnumerable<T>`
        // =====================================================================
        public int Count => _list.Count;
        public bool IsReadOnly => false;

        public void Clear() => _list.Clear();
        public bool Contains(T item) => _list.Contains(item);
        public void CopyTo(T[] array, int arrayIndex) => _list.CopyTo(array, arrayIndex);
        public bool Remove(T item) => _list.Remove(item);

        public IEnumerator<T> GetEnumerator() => _list.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    class Program
    {
        static void Main()
        {
            // Programming against the `ISet<string>` interface contract:
            ISet<string> backendSkills = new SimpleSet<string>();

            Console.WriteLine($"Added C#   : {backendSkills.Add("C#")}");   // True
            Console.WriteLine($"Added SQL  : {backendSkills.Add("SQL")}");  // True
            Console.WriteLine($"Added C#   : {backendSkills.Add("C#")}");   // False (duplicate blocked!)
            Console.WriteLine($"Count      : {backendSkills.Count}");       // 2

            string[] devOpsSkills = { "SQL", "Linux", "Docker" };

            // Set Union: { C#, SQL } ∪ { SQL, Linux, Docker } -> { C#, SQL, Linux, Docker }
            backendSkills.UnionWith(devOpsSkills);
            Console.WriteLine("After UnionWith : " + string.Join(", ", backendSkills));

            // Set Intersect: { C#, SQL, Linux, Docker } ∩ { SQL, Linux, Docker } -> { SQL, Linux, Docker }
            backendSkills.IntersectWith(devOpsSkills);
            Console.WriteLine("After Intersect : " + string.Join(", ", backendSkills));

            // Set Except: { SQL, Linux, Docker } \ { SQL } -> { Linux, Docker }
            backendSkills.ExceptWith(new[] { "SQL" });
            Console.WriteLine("After ExceptWith: " + string.Join(", ", backendSkills));
        }
    }
}