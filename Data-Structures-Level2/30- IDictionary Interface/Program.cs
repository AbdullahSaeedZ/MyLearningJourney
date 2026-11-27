/*
================================================================================
IDictionary<TKey, TValue> — Key-Value Lookup & Associative Mapping Contract
================================================================================

1. THE PROBLEM (`IList<T>` REQUIRES AN INTEGER INDEX—NOT A REAL-WORLD KEY):
- With `IList<T>`, you grab items using numeric positions: `users[0]`, `users[1]`.
- Now ask yourself: **How do you look up a user's record using their National ID 
  ("109823465112") or username ("abufahad") directly—without scanning the entire 
  list from index 0?**
- `IList<T>` only understands `int` indices. It has no contract for pairing a 
  **unique key** with a **value** or looking up data by key.



2. CORE IDEA (`IDictionary<TKey, TValue>` = `ICollection<KeyValuePair<TKey, TValue>>` + KEY OPERATIONS):

- `IDictionary<TKey, TValue>` (in `System.Collections.Generic`;
 non-generic `IDictionary` lives in `System.Collections`)
  treats every entry as a single 
  struct: **`KeyValuePair<TKey, TValue>`**.
  
- It inherits from `ICollection<KeyValuePair<TKey, TValue>>` and adds **6 key-based 
  contract members**:

  Inheritance Chain:
  IEnumerable  ──►  IEnumerable<KeyValuePair<K,V>>  ──►  ICollection<KeyValuePair<K,V>>  ──►  IDictionary<K,V>
                                                                                              (this[key], Keys, Values,
                                                                                               Add(k,v), ContainsKey,
                                                                                               Remove(k), TryGetValue)


  The New Members Added by `IDictionary<TKey, TValue>`:
  1. `TValue this[TKey key] { get; set; }`       -> Key Indexer: reads value by key (throws `KeyNotFoundException` if missing);
                                                    on `set`, updates existing key OR inserts a new pair if missing!
  2. `ICollection<TKey> Keys { get; }`           -> Returns a read-only view/collection of all keys.
  3. `ICollection<TValue> Values { get; }`       -> Returns a read-only view/collection of all values.
  4. `void Add(TKey key, TValue value)`          -> Adds a new pair (throws `ArgumentException` if `key` already exists!).
  5. `bool ContainsKey(TKey key)`                -> Checks if `key` exists in the dictionary.
  6. `bool Remove(TKey key)`                     -> Deletes the pair matching `key` (`true` if removed, `false` if not found).
  7. `bool TryGetValue(TKey key, out TValue val)`-> Safe lookup: returns `true` + sets `val` if found; returns `false` + `default` if missing (NO exception!).


3. KEY IMPLEMENTATIONS IN .NET & IMPORTANT NOTE ON `SimpleDictionary`:
- Built-in classes implementing `IDictionary<TKey, TValue>`:
  * `Dictionary<TKey, TValue>`           -> Hash table ($O(1)$ average lookup, unordered).
  * `SortedDictionary<TKey, TValue>`     -> Red-Black tree ($O(\log n)$ lookup, keeps keys sorted).
  * `ConcurrentDictionary<TKey, TValue>` -> Thread-safe hash table for multi-threaded code.
- **Note on `SimpleDictionary` below:** It backs the contract with a `List<KeyValuePair<TKey, TValue>>` 
  just to demonstrate the interface rules simply—so its lookups are $O(n)$ loops rather 
  than $O(1)$ hash buckets like the real `Dictionary<TKey, TValue>`.
================================================================================
*/

using System;
using System.Collections;
using System.Collections.Generic;

namespace SimpleDictionaryDemo
{
    public class SimpleDictionary<TKey, TValue> : IDictionary<TKey, TValue>
    {
        private List<KeyValuePair<TKey, TValue>> _list = new List<KeyValuePair<TKey, TValue>>();

        // =====================================================================
        // 1. NEW MEMBERS REQUIRED BY `IDictionary<TKey, TValue>` (KEY-BASED)
        // =====================================================================

        // Key Indexer: `dict[key]`
        // - get: returns matching value or throws KeyNotFoundException
        // - set: overwrites value if key exists, otherwise adds a new KeyValuePair (upsert behavior!)
        public TValue this[TKey key]
        {
            get
            {
                foreach (var kvp in _list)
                {
                    if (Equals(kvp.Key, key))
                    {
                        return kvp.Value;
                    }
                }
                throw new KeyNotFoundException($"The given key '{key}' was not present in the dictionary.");
            }
            set
            {
                bool found = false;
                for (int i = 0; i < _list.Count; i++)
                {
                    if (Equals(_list[i].Key, key))
                    {
                        _list[i] = new KeyValuePair<TKey, TValue>(key, value);
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    _list.Add(new KeyValuePair<TKey, TValue>(key, value));
                }
            }
        }

        public ICollection<TKey> Keys => _list.ConvertAll(kvp => kvp.Key);

        public ICollection<TValue> Values => _list.ConvertAll(kvp => kvp.Value);

        // Strict insert: throws ArgumentException on duplicate keys (unlike `dict[key] = value`)
        public void Add(TKey key, TValue value)
        {
            foreach (var kvp in _list)
            {
                if (Equals(kvp.Key, key))
                {
                    throw new ArgumentException("An element with the same key already exists.");
                }
            }
            _list.Add(new KeyValuePair<TKey, TValue>(key, value));
        }

        public bool ContainsKey(TKey key)
        {
            foreach (var kvp in _list)
            {
                if (Equals(kvp.Key, key))
                {
                    return true;
                }
            }
            return false;
        }

        public bool Remove(TKey key)
        {
            for (int i = 0; i < _list.Count; i++)
            {
                if (Equals(_list[i].Key, key))
                {
                    _list.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        // Safe lookup without throwing KeyNotFoundException when a key does not exist
        public bool TryGetValue(TKey key, out TValue value)
        {
            foreach (var kvp in _list)
            {
                if (Equals(kvp.Key, key))
                {
                    value = kvp.Value;
                    return true;
                }
            }
            value = default!;
            return false;
        }


        // =====================================================================
        // 2. INHERITED FROM `ICollection<KeyValuePair<TKey, TValue>>`
        // =====================================================================
        public int Count => _list.Count;

        public bool IsReadOnly => false;

        public void Add(KeyValuePair<TKey, TValue> item) => Add(item.Key, item.Value);

        public void Clear() => _list.Clear();

        public bool Contains(KeyValuePair<TKey, TValue> item) => _list.Contains(item);

        public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) => _list.CopyTo(array, arrayIndex);

        public bool Remove(KeyValuePair<TKey, TValue> item) => _list.Remove(item);


        // =====================================================================
        // 3. INHERITED FROM `IEnumerable<KeyValuePair<TKey, TValue>>` & `IEnumerable`
        // =====================================================================
        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() => _list.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Programming against the `IDictionary<int, string>` interface contract:
            IDictionary<int, string> myDictionary = new SimpleDictionary<int, string>();

            // Adding key-value pairs (duplicate key here would throw ArgumentException)
            myDictionary.Add(1, "One");
            myDictionary.Add(2, "Two");
            myDictionary.Add(3, "Three");

            // Accessing and updating by key using the indexer (`this[TKey key]`)
            Console.WriteLine($"Element with key 2: {myDictionary[2]}");
            myDictionary[2] = "Two Updated";
            Console.WriteLine($"Updated element with key 2: {myDictionary[2]}");

            // Safe lookup without risking KeyNotFoundException
            if (myDictionary.TryGetValue(99, out string? missingValue))
                Console.WriteLine($"Found 99: {missingValue}");
            else
                Console.WriteLine("Key 99 not found (handled safely via TryGetValue).");

            // Iterating over KeyValuePair<int, string> structs
            Console.WriteLine("\nIterating over the dictionary:");
            foreach (var kvp in myDictionary)
            {
                Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
            }

            // Checking and removing by key
            if (myDictionary.ContainsKey(3))
            {
                Console.WriteLine("\nContains key 3, removing...");
                myDictionary.Remove(3);
            }

            Console.WriteLine("\nDictionary after removing key 3:");
            foreach (var kvp in myDictionary)
            {
                Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
            }
        }
    }
}