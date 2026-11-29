/*
   ================================================================================
   Lesson 3: General Tree — The Unrestricted Branching Tree
   ================================================================================
   
   1. THE PROBLEM (REAL HIERARCHIES DO NOT LIMIT HOW MANY CHILDREN A NODE CAN HAVE):
   - Now ask yourself: In a real folder system (C:\), a company org chart, or an 
     HTML <body> tag, can you predict ahead of time whether a folder has 0 files, 
     2 subfolders, or 50 subfolders?!
   - No—real-world hierarchies need ZERO restriction on how many children a single 
     node can own.
   
   
   2. CORE IDEA (WHAT A GENERAL TREE IS — & HOW IT DIFFERS FROM BINARY TREES):
   - A General Tree is a tree with NO cap on node degree: any node can have 0, 1, 2, 
     or N children (under the hood, it acts like a non-linear linked list where 
     each node holds a collection of child references instead of a single Next link).
     
   - How it differs from specialized trees you will study next:
     * General Tree: Each node can have ANY number of children (0 to N).
     * Binary Tree (next topic): Restricts every node to AT MOST 2 children (Left 
       and Right) for fast searching and sorting algorithms.
   
     General Tree (Unrestricted: 0 to N Children per Node):
                                ┌───┐
                                │ A │  ◄── Root (3 children)
                                └─┬─┘
                  ┌───────────────┼───────────────┐
                  ▼               ▼               ▼
                ┌───┐           ┌───┐           ┌───┐
                │ B │           │ F │           │ J │  ◄── J has 4 children!
                └─┬─┘           └─┬─┘           └─┬─┘
             ┌────┼────┐       ┌──┴──┐     ┌────┬─┴─┬────┐
             ▼    ▼    ▼       ▼     ▼     ▼    ▼   ▼    ▼
           ┌───┐┌───┐┌───┐   ┌───┐ ┌───┐ ┌───┐┌───┐┌───┐┌───┐
           │ C ││ D ││ E │   │ G │ │ H │ │ K ││ L ││ M ││ N │
           └───┘└───┘└───┘   └───┘ └───┘ └───┘└───┘└─┬─┘└───┘
                                                   ┌─┴─┐
                                                   ▼   ▼
                                                 ┌───┐┌───┐
                                                 │ P ││ Q │
                                                 └───┘└───┘
   
   
   3. KEY PROPERTIES OF A GENERAL TREE:
   - Zero Degree Limit: Every node can have anywhere from 0 to N children—no cap 
     on how many branches a parent can have.
   - Recursive Structure: Every child node plus its descendants forms a complete 
     General Tree on its own (a subtree).
   - Edges = Nodes - 1: A General Tree with N nodes always has exact N - 1 edges, 
     guaranteeing no cycles and one unique path between any two nodes.
   
   
   4. WHERE GENERAL TREES ARE USED IN REAL SOFTWARE:
   - File Systems: Directories are internal nodes; files are leaves (system -> 
     lib -> Access -> Plugin -> List -> file.txt).
   - Company Org Charts: CEO -> Managers -> Employees.
   - HTML / XML DOM: <html> -> <head>, <body> -> <h1>, <a>, <p>.
   - Abstract Syntax Trees (ASTs): Compilers parse expressions like 2 * (7 + 3) 
     into operator/operand branches.
   - Decision Trees: Branching yes/no rules used in workflows and machine learning.
   ================================================================================
   * /