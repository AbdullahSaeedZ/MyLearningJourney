/*
================================================================================
Lesson 1: Introduction to Tree Data Structures (Linear vs. Hierarchical)
================================================================================

1. THE PROBLEM (EVERY DATA STRUCTURE YOU LEARNED SO FAR IS A STRAIGHT LINE):

- Arrays (`T[]`), `List<T>`, `LinkedList<T>`, `Stack<T>`, and `Queue<T>` are all 
  **linear** data structures: items sit one after another in a single sequence.
 
- Now ask yourself: **How do you store a folder system (folders inside folders 
  inside folders), a company org chart, or an HTML page where one tag wraps 
  dozens of child tags?!**
  
- A straight line cannot naturally express "one item owns many sub-items, and 
  each sub-item owns its own sub-items."


2. CORE IDEA (BRANCHING HIERARCHY: NODES CONNECTED BY EDGES):
- A **Tree** is a **non-linear, hierarchical** data structure made of **Nodes** 
  (data boxes) connected by **Edges** (links/arrows).
  
- Instead of moving left-to-right in a line, a tree starts from **one single Root** 
  at the top and branches downward into parent-child relationships—with **one 
  unique path** from the root to every node (no loops or cycles!).

  Linear Data Structure (Array / LinkedList):
  ┌───┐   ┌───┐   ┌───┐   ┌───┐
  │ A │──►│ B │──►│ C │──►│ D │   (One line: 1 before, 1 after)
  └───┘   └───┘   └───┘   └───┘



  Hierarchical Data Structure (Tree):
               ┌───┐
               │ A │  ◄── Root (Topmost node, no parent)
               └─┬─┘
           ┌─────┴─────┐       ◄── Edges (Links)
           ▼           ▼
         ┌───┐       ┌───┐
         │ B │       │ C │     ◄── Branching children
         └─┬─┘       └─┬─┘
        ┌──┴──┐     ┌──┴──┐
        ▼     ▼     ▼     ▼
      ┌───┐ ┌───┐ ┌───┐ ┌───┐
      │ D │ │ E │ │ F │ │ G │  ◄── Bottom nodes (Leaves)
      └───┘ └───┘ └───┘ └───┘


3. WHERE REAL SOFTWARE USES TREES EVERY DAY:
- **File Systems:** `C:\` (Root) ──► `Users` ──► `AbuFahad` ──► `Projects\Program.cs`.
- **HTML / XML DOM:** `<html>` ──► `<body>` ──► `<div>` ──► `<p>`.
- **Database Indexes:** B-Trees / B+ Trees let SQL Server locate 1 row among 
  millions in a few hops instead of scanning every row linearly.
- **Compiler Syntax Trees (ASTs):** How C# parses `2 + (3 * 4)` by evaluating 
  child branches before parent operations.
- **Routing & Autocomplete:** Tries (prefix trees) power instant search suggestions.


4. QUICK PREVIEW OF WHAT IS NEXT:
- **Lesson 2:** Tree Terminologies (Parent, Child, Sibling, Leaf, Ancestor, 
  Descendant, Subtree, Depth/Level, Height) using a full reference tree.
================================================================================
*/

