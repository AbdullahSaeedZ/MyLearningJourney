/*
================================================================================
IComparer<T> — External Custom Sorting Rules (Multiple Ways to Sort One Class)
================================================================================

1. THE PROBLEM (`IComparable<T>` LOCKS YOU INTO ONE SINGLE SORT ORDER):
- With `IComparable<T>`, `Person` sorted itself by `Age` (`people.Sort()`).
- Now ask yourself: **What if on one screen you need `people` sorted by `Name` 
  (A–Z), on another screen by `Age` descending, OR what if `Person` comes from 
  a third-party library whose source code you cannot touch?!**
- `IComparable<T>` lives *inside* the class, so you only get **one** hardcoded 
  sort rule—and if you don't own the class, you can't add `IComparable<T>` at all.


2. CORE IDEA (`IComparer<T>` = PLUGGABLE EXTERNAL SORTER CLASSES):
- `IComparer<T>` (in `System.Collections.Generic`; non-generic `IComparer` is in 
  `System.Collections`) separates the **sorting logic** from the **data class**.
- Instead of `Person` comparing `this` to `other`, you create separate dedicated 
  comparer classes that implement **1 single method**:
  `int Compare(T? x, T? y)`

  How `Compare(x, y)` Signals Order:
  ┌─────────────────────────┬──────────────────────────────────────────────────┐
  │ Return Value            │ Meaning to `.Sort(comparer)`                     │
  ├─────────────────────────┼──────────────────────────────────────────────────┤
  │ Negative (`< 0`, e.g -1)│ `x` comes **BEFORE** `y` (x < y)                 │
  │ Zero (`0`)              │ `x` and `y` are **EQUAL** in sort order          │
  │ Positive (`> 0`, e.g +1)│ `x` comes **AFTER** `y` (x > y)                  │
  └─────────────────────────┴──────────────────────────────────────────────────┘
  *(Null convention: Both `null` -> `0`; `x == null` -> `-1`; `y == null` -> `1`.)*


3. `IComparable<T>` vs. `IComparer<T>` AT A GLANCE:
  ┌──────────────────┬─────────────────────────────┬─────────────────────────────┐
  │ Feature          │ IComparable<T>              │ IComparer<T>                │
  ├──────────────────┼─────────────────────────────┼─────────────────────────────┤
  │ Namespace        │ `System`                    │ `System.Collections.Generic`│
  │ Where it lives   │ **Inside** the target class │ **Outside** in separate class│
  │ Method signature │ `int CompareTo(T? other)`   │ `int Compare(T? x, T? y)`   │
  │ Number of rules  │ Only **1** default order    │ **Unlimited** custom orders │
  │ How it's called  │ `people.Sort()`             │ `people.Sort(new Sorter())` │
  └──────────────────┴─────────────────────────────┴─────────────────────────────┘
================================================================================
*/

using System;
using System.Collections.Generic;

namespace IComparerPractice;

// Data class: Note that `Person` does NOT even need to implement `IComparable<Person>`!
public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public override string ToString()
    {
        return $"{Name}, {Age} years old";
    }
}

// =============================================================================
// YOUR TASK 1: CREATE AN EXTERNAL COMPARER TO SORT `Person` BY `Name` (A -> Z)
// =============================================================================
public class PersonNameComparer : IComparer<Person>
{
    // REQUIRED BY `IComparer<Person>` CONTRACT:
    // Hint 1: Handle nulls first (if ReferenceEquals(x, y) return 0; if x is null return -1; if y is null return 1;).
    // Hint 2: Compare `x.Name` against `y.Name` using `string.Compare(x.Name, y.Name, StringComparison.Ordinal)`.
    public int Compare(Person? x, Person? y)
    {
        if (x is null) return -1;
        if (y is null) return 1;
        if (ReferenceEquals(x, y)) return 0;

        return string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
    }
}

// =============================================================================
// YOUR TASK 2: CREATE AN EXTERNAL COMPARER TO SORT `Person` BY `Age` DESCENDING
// =============================================================================
public class PersonAgeDescendingComparer : IComparer<Person>
{
    // REQUIRED BY `IComparer<Person>` CONTRACT:
    // Hint 1: Handle nulls first just like Task 1.
    // Hint 2: To sort descending (oldest first), compare `y.Age` to `x.Age` instead of `x.Age` to `y.Age`!
    public int Compare(Person? x, Person? y)
    {
        if (x is null) return -1;
        if (y is null) return 1;
        if (ReferenceEquals(x, y)) return 0;

        return y.Age.CompareTo(x.Age);
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<Person> people = new List<Person>
        {
            new Person("John", 30),
            new Person("Jane", 25),
            new Person("Doe", 28),
        };

        // 1. Sort using external Name comparer:
        people.Sort(new PersonNameComparer());
        Console.WriteLine("People sorted by Name (A-Z):");
        foreach (Person person in people)
        {
            Console.WriteLine(person);
        }

        // 2. Sort the exact same list using external Age Descending comparer:
        people.Sort(new PersonAgeDescendingComparer());
        Console.WriteLine("\nPeople sorted by Age (Oldest first):");
        foreach (Person person in people)
        {
            Console.WriteLine(person);
        }
    }
}