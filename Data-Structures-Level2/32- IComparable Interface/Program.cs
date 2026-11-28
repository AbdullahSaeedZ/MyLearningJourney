/*
================================================================================
IComparable<T> — Teaching a Custom Class How to Order & Sort Itself
================================================================================

1. THE PROBLEM (`people.Sort()` HAS NO CLUE HOW TO COMPARE CUSTOM OBJECTS):
- Calling `.Sort()` on `List<int>` or `List<string>` works out of the box because 
  numbers and strings already know how to compare themselves.
- Now ask yourself: **You create a `Person` class with `Name` and `Age`—if you 
  call `people.Sort()`, how does C# know whether to sort by `Name`, by `Age`, 
  or which `Person` comes first?!**
- Without a comparison rule, `people.Sort()` throws an `InvalidOperationException` 
  at runtime ("Failed to compare two elements in the array").


2. CORE IDEA (`IComparable<T>` = DEFAULT INTERNAL SORT ORDER CONTRACT):
- `IComparable<T>` (in the `System` namespace) lets a class define its **natural, 
  default ordering** against another instance of the same type `T`.
- It requires **1 single method**:
  `int CompareTo(T? other)`

  How `CompareTo` Signals Order (The 3 Return Values):
  ┌─────────────────────────┬──────────────────────────────────────────────────┐
  │ Return Value            │ Meaning to `.Sort()`                             │
  ├─────────────────────────┼──────────────────────────────────────────────────┤
  │ Negative (`< 0`, e.g -1)│ `this` comes **BEFORE** `other` (this < other)   │
  │ Zero (`0`)              │ `this` and `other` are **EQUAL** in sort order   │
  │ Positive (`> 0`, e.g +1)│ `this` comes **AFTER** `other` (this > other)    │
  └─────────────────────────┴──────────────────────────────────────────────────┘
  *(Rule of thumb: By .NET convention, a non-null instance is always greater 
  than `null`, so if `other == null`, return `1`.)*


3. LIMITATION & BRIDGE TO NEXT LESSON (`IComparer<T>`):
- `IComparable<T>` lives **inside** the `Person` class, meaning a class can only 
  have **ONE** default sort rule (e.g., by `Age`).
- What if later you also want to sort the same `Person` list by `Name` or `Age` 
  descending without rewriting `Person`? That is where **`IComparer<T>`** comes 
  in (separate external sorter classes — covered in the next lesson).
================================================================================
*/

using System;
using System.Collections.Generic;

namespace IComparablePractice;

// =============================================================================
// YOUR TASK: MAKE `Person` SORTABLE BY `Age` USING `IComparable<Person>`
// =============================================================================
public class Person : IComparable<Person>
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    // REQUIRED BY `IComparable<Person>` CONTRACT:
    // Hint 1: Handle the `other == null` edge case first (what should `this` return vs null?).
    // Hint 2: Delegate the comparison directly to `int`'s built-in `.CompareTo(...)` on `Age`.
    public int CompareTo(Person? other)
    {
        if (other is null) return 1;
        return this.Age.CompareTo(other.Age);
    }

    public override string ToString()
    {
        return $"{Name}, {Age} years old";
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

        // Calls your `Person.CompareTo(...)` implementation under the hood!
        people.Sort();

        Console.WriteLine("People sorted by age:");
        foreach (Person person in people)
        {
            Console.WriteLine(person.ToString());
        }
    }
}