/*
   ================================================================================
    Binary Tree — Clarifying the Core Data Structure vs. Its Specialized Types
   ================================================================================
   
   1. THE PROBLEM (UNLIMITED CHILDREN MAKE SEARCHING & ORDERING CHAOTIC):
   - In a General Tree, every node can hold 0 to N children.
   
   - Now ask yourself: If a node can have 50 children in no particular order, how
     do you decide which branch to take when searching for a number, or how do you
     represent a strict two-way choice (Left vs. Right)?
     
   - To build fast search algorithms and predictable two-way branches, we restrict
     each node to AT MOST TWO children.
   
   
   
   2. WHAT IS A BINARY TREE? (DATA STRUCTURE vs. SEARCHING TECHNIQUE):
   - Clear Distinction (No Mixed Terms):
     - A Binary Tree is a DATA STRUCTURE — NOT a searching technique by itself.
    
   - It is a specialized tree where every node has 0, 1, or AT MOST 2 children,
       explicitly named Left Child and Right Child (an empty tree with 0 nodes is
       also valid).
       
   - Because a raw Binary Tree has NO sorting rule on its values, searching it
       still requires checking every node one by one — O(n).
       
   - Searching techniques (like Binary Search on a tree) only appear when you
       add ordering rules on top of a Binary Tree to create a Binary Search Tree (BST).
   
     General Tree (0 to N Children)        Binary Tree (0, 1, or 2 Children Max)
                [ A ]                                      [ 8 ]
              /   |   \                                   /     \
           [B]   [F]   [J]                             [ 3 ]   [ 10 ]
          / | \       / | | \                          /   \        \
        [C][D][E]   [K][L][M][N]                    [ 1 ] [ 6 ]    [ 14 ]
                                                          /   \      /
                                                       [ 4 ] [ 7 ][ 13 ]
                                                       
                                               (Notice: [10] has 1 right child,
                                                [14] has 1 left child, [1] has 0)
   
   
   
   
   3. THE MAIN TYPES & SPECIALIZATIONS BUILT ON TOP OF BINARY TREES:
   - Think of "Binary Tree" as the base shape (max 2 children per node). Depending
     on what rules you add to that shape, you get distinct structures:
   
     A. Plain Binary Tree (Base Data Structure — Structure Only, No Value Order)
   - Rule: Max 2 children per node called Left & Right. Values can sit anywhere.
   - Used for: Expression Trees (e.g., 2 * (7 + 3)) and Decision Trees (Yes/No).
   - .NET Connection: Expression Trees are the exact mechanism behind LINQ
          and Entity Framework (EF)—EF inspects your C# lambda expression tree
          (such as u => u.Age > 18) and translates its nodes into SQL!
   
            Expression Tree: 2 * (7 + 3)          Decision Tree (Yes / No):
                       [ * ]                            [ Know Trees? ]
                      /     \                            /           \
                   [ 2 ]   [ + ]                       YES            NO
                          /     \                      /               \
                       [ 7 ]   [ 3 ]            [ Implemented? ]   [ Want to Learn? ]
   
   
   
   
     B. Binary Search Tree — BST (Data Structure + Ordering Rule for Fast Search)
   - Is it a new Data Structure? YES. Even though it uses the exact same node
          layout (Value, Left, Right) as a plain Binary Tree, adding a strict rule
          ("invariant") to how data is arranged defines a new data structure.
          
   - Rule: Every node's LEFT subtree holds smaller values (< node), and its
          RIGHT subtree holds larger values (> node).
          
   - Role: Because values are ordered, you can eliminate half the remaining
          tree at every step (Binary Search) for fast O(log n) lookup, insertion,
          and deletion (when balanced).
   
   From any node, the subnodes are as follows:
   left nodes are smaller, right nodes are larger:
   
                       [ 8 ]
                      /     \
         All < 8 ◄─ [ 3 ]   [ 10 ] ─► All > 8
                   /   \         \
                [ 1 ] [ 6 ]     [ 14 ]
   
   
     C. Self-Balancing Binary Search Trees (AVL Tree & Red-Black Tree)
     
   - Problem with plain BST (see below diagram): A plain BST does NOT control tree shape. If you
          insert sorted data (e.g., 10 -> 20 -> 30 -> 40), every new node piles
          up down ONE single branch side — turning the tree into a long one-sided
          chain (just like a Linked List). Searching then has to visit every node
          down that side one by one instead of cutting the tree in half, degrading
          performance from O(log n) back to O(n).
          
   - What are AVL & Red-Black Trees? They are two famous self-balancing BST
          algorithms that solve this one-sided piling problem (AVL is named after
          its inventors, Adelson-Velsky & Landis; Red-Black uses node coloring
          rules).
          
   - Rule: Both automatically rotate/rearrange nodes during insert and delete
          so Left and Right subtree heights stay nearly equal (Height Diff <= 1),
          preventing one-sided chains and guaranteeing O(log n) speed even in the
          worst case.
          
   - .NET Connection: SortedDictionary<TKey, TValue> and SortedSet<T> use a
          Red-Black Tree under the hood!
          
          
     - Balance Factor Formula: Balance Factor = Height(Left) - Height(Right)
         - Measures how tilted a node is:
           *  0  -> Left and Right subtrees have the exact same height (perfectly balanced).
           * +1  -> Left subtree is 1 level taller than Right (still balanced).
           * -1  -> Right subtree is 1 level taller than Left (still balanced).
           * >= +2 or <= -2 -> Unbalanced (triggers rotations in AVL/Red-Black trees).
           *(Note: An empty/null child has Height = -1, while a leaf node has Height = 0.)*

           Balanced (diff = 0)        Unbalanced Right-Heavy (diff = -2!)     One-Sided Chain (diff = -3!)
              [ 13 ] (diff = 0)               [ 13 ] (diff = -2!)                [ 10 ] (diff = -3!)
             /      \                        /      \                                 \
          [ 11 ]   [ 15 ]                 [ 11 ]   [ 15 ]                            [ 20 ]
         /     \   /     \                        /      \                                \
       [ 9 ] [12] [14] [17]                    [ 14 ]   [ 17 ]                           [ 30 ]
                                                           \                                  \
                                                          [ 19 ]                             [ 40 ]

         How [ 13 ] in the middle diagram gets diff = -2:
         - Left subtree  ([11] is a leaf)            -> Height(Left)  = 0
         - Right subtree ([15] -> [17] -> [19])      -> Height(Right) = 2
         - Balance Factor = 0 - 2 = -2 (Right side is 2 levels deeper -> Unbalanced!)
   
   
   
   
   4. QUICK SUMMARY CHEAT SHEET (NO MORE CONFUSION):
   - Binary Tree      -> Base Data Structure (max 2 children: Left & Right; no sorting).
   - Expression Tree  -> Binary Tree storing operators & operands (used by LINQ & EF to translate lambdas into SQL).
   - Decision Tree    -> Binary Tree (or multi-way tree) modeling Yes/No choices.
   - BST              -> Ordered Binary Tree (Left < Parent < Right) enabling fast search.
   - AVL / Red-Black  -> Self-balancing BSTs that prevent one-sided chains (Red-Black powers SortedSet<T> & SortedDictionary<TKey, TValue>).
   ================================================================================

   */
   
   