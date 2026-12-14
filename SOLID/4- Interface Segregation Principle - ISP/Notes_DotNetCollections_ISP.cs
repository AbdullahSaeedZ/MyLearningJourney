namespace _4__Interface_Segregation_Principle___ISP;

// =============================================================================
// REAL-WORLD ISP IN .NET: THE COLLECTION INTERFACES HIERARCHY
// =============================================================================
//
// How did Microsoft apply Interface Segregation Principle (ISP) in .NET's Base Class Library (BCL)?
//
// Instead of dumping every possible collection operation (looping, counting, adding, removing,
// indexing by position) into one giant "fat" IMasterCollection<T> interface, Microsoft segregated
// collection capabilities into small, layered interfaces:
//
//                        [ IEnumerable<T> ]
//                         + GetEnumerator()          <-- Capability 1: Read-only forward iteration (foreach)
//                                 ▲
//                 ┌───────────────┴───────────────┐
//                 │                               │
//     [ IReadOnlyCollection<T> ]          [ ICollection<T> ]
//      + Count                             + Count
//                 ▲                        + Add(T), Remove(T), Clear(), Contains(T)
//                 │                               ▲
//      [ IReadOnlyList<T> ]               [ IList<T> ]
//       + this[int index]                  + this[int index]
//                                          + Insert(int, T), RemoveAt(int)
//
//
// Why this matters (ISP + LSP working together):
// -----------------------------------------------------------------------------
// 1. HashSet<T> implements ICollection<T>, NOT IList<T>:
//    - A HashSet can add/remove items and track Count, so it implements ICollection<T>.
//    - A HashSet is unordered and has no positional index (myHashSet[0] makes no sense).
//    - Because indexing lives separately in IList<T>, HashSet<T> is NOT forced to implement
//      an indexer or throw NotSupportedException (which would violate LSP).
//
// 2. Arrays (T[]) vs. Read-Only Views:
//    - Exposing a method parameter or return type as IReadOnlyList<T> or IEnumerable<T>
//      protects callers from accidentally calling .Add() or .Clear() on data they should only read.
//
// 3. Golden Rule for Your Own Methods (Depend on the Narrowest Interface):
//    - If your method only loops over items with foreach -> accept IEnumerable<T> (NOT List<T>).
//    - If your method needs .Count without modifying items -> accept IReadOnlyCollection<T>.
//    - If your method needs positional access items[i] without modifying -> accept IReadOnlyList<T>.
//    - Only accept ICollection<T> or IList<T> when your method actually mutates the collection.
// =============================================================================

public static class DotNetCollectionsIspDemo
{
    // Good ISP Practice:
    // This method only iterates over names. By accepting the narrowest interface (IEnumerable<string>),
    // it works seamlessly with arrays, List<T>, HashSet<T>, Queue<T>, or LINQ queries—without forcing
    // callers to convert their data into a List<T>.
    public static void PrintAllNames(IEnumerable<string> names)
    {
        foreach (string name in names)
        {
            Console.WriteLine(name);
        }
    }

    public static void RunDemo()
    {
        List<string> listNames = new() { "Abdullah", "Yasser" };
        HashSet<string> uniqueNames = new() { "Nora", "Sara" };
        string[] arrayNames = { "Omar", "Ali" };

        // All three collections satisfy the narrow IEnumerable<string> contract:
        PrintAllNames(listNames);
        PrintAllNames(uniqueNames);
        PrintAllNames(arrayNames);
    }
}