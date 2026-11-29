/*
  ================================================================================
   Lesson 2: Tree Data Structure — Core Terminologies
   ================================================================================
   
   1. THE PROBLEM (YOU CANNOT CODE OR TRAVERSE A TREE WITHOUT A SHARED MAP):
   - In arrays, you only needed "index" and "length."
   
   - Now ask yourself: **When a tree branches out into dozens of nodes, how do you
     describe where a node sits, how far down it is, which nodes belong to its
     branch, or how tall the entire tree is?!**
     
   - Without exact terms for positions, relationships, and measurements, every
     tree algorithm (search, insert, delete, traversal) becomes impossible to follow.
   
   
   2. MASTER REFERENCE TREE DIAGRAM (EVERY TERM BELOW MAPS TO THIS TREE):
   
     Level 0 ─────────────────────────── [ A ] ◄── Root (Key = A)
                                       /       \
                            Edge ──► /           \
                                   /               \
     Level 1 ────────────────── [ B ]             [ C ] ◄── Subtree rooted at C:
                               /     \           /     \     includes { C, G, F, J, O, P }
                             /         \       /         \
     Level 2 ──────────── [ D ]       [ E ] [ G ]       [ F ]
                           /           /       ▲           \
                         /           /      Siblings         \
     Level 3 ──────── [ H ]       [ I ]    (G & F)          [ J ]
                     /     \     /     \                   /     \
     Level 4 ──── [ K ]   [ L ] [ M ] [ N ]             [ O ]   [ P ]
                    ▲       ▲     ▲     ▲                 ▲       ▲
                    └───────┴─────┴─────┴─────────────────┴───────┘
                             Leaf Nodes (plus [ G ] at Level 2!)
   
    * Tree Height = 4 (longest edge count from Root [A] down to [K, L, M, N, O, P])
   
   
   3. STRUCTURAL PARTS (WHAT A TREE IS MADE OF):
   - **Node:** An element that stores data (its **Key**) plus references/pointers to
     its child nodes.
     
   - **Edge:** The directed link connecting a parent node to a child node.
   
   - **Root Node:** The single topmost node with **no parent** (`A`). A non-empty
     tree has **exactly one** root and **one unique path** from the root to every node.
     
   - **Leaf Node (External Node):** Any node with **zero children**
    (`K, L, M, N, O, P` and `G` — notice a leaf does NOT have to sit on the bottom level!).
     
   - **Internal Node:** Any node with **at least one child** (`A, B, C, D, E, F, H, I, J`).
   
   - **Subtree:** Any node together with **all** of its descendants 
   (e.g., `C` plus `{ G, F, J, O, P }` forms a valid subtree).
   
   
   
   4. NODE RELATIONSHIPS (HOW NODES RELATE TO EACH OTHER):
   - **Parent:** The immediate predecessor one edge above a node (`B` is parent of `D, E`).
   
   - **Child:** An immediate successor one edge below a parent (`D, E` are children of `B`).
   
   - **Siblings:** Nodes that share the **exact same parent** (`D` and `E` are siblings;
     `G` and `F` are siblings; `E` and `G` are NOT siblings because their parents differ).
     
   - **Ancestors:** All predecessors on the path from the Root down to that node
     (Ancestors of `E` = `{ A, B }`; Ancestors of `M` = `{ A, B, E, I }`).
     
   - **Descendants:** All nodes reachable by moving downward from a node—children,
     grandchildren, etc. (Descendants of `B` = `{ D, H, K, L, E, I, M, N }`).
     
   - **Neighbors:** Only the immediate **parent** or **children** of a node
     (Neighbors of `B` = `{ A, D, E }`).
   
   
   5. MEASUREMENTS (HOW WE MEASURE POSITION & SIZE):
   - **Depth / Level (Top-Down Distance from Root):**
     * The number of **edges** on the path from the **Root** down to that node.
     * Root `A` is always at Level/Depth 0; `B, C` are at 1; `K` is at 4.
 
   - **Height (Bottom-Up Longest Distance to a Leaf):**
     * Height of a Node: The number of edges on the longest downward path
       from that node to a leaf (a leaf node itself has Height = 0; `J` has Height = 1;
       `C` has Height = 3 via `C -> F -> J -> O`).
     * Height of the Tree: The height of its Root node (`A` -> Height = 4).
   
   - *  Quick Contrast:
   
   Height (bottom-to-top): Just like measuring how tall a building is from the ground up — count edges upward from the deepest leaf (0) up to your node.
   Depth (top-to-bottom): Just like measuring how deep a diver goes below the surface — count edges downward from the root (0) down to your node.
   
   DEPTH (Diver: Top ──► Down)             HEIGHT (Building: Bottom ──► Up)
     Count edges down from Root (0)          Count edges up from deepest Leaf (0)
   
           ┌───┐                                   ┌───┐
     0 ──► │ A │  (Surface)                  2 ──► │ A │  (Roof)
           └─┬─┘                                   └─┬─┘
         ┌───┴───┐                               ┌───┴───┐
         ▼       ▼                               ▼       ▼
       ┌───┐   ┌───┐                           ┌───┐   ┌───┐
   1 ► │ B │   │ C │                       1 ► │ B │   │ C │ ◄ 0 (Leaf)
       └─┬─┘   └───┘                           └─┬─┘   └───┘
         ▼                                       ▼
       ┌───┐                                   ┌───┐
   2 ► │ D │  (Deepest)                    0 ► │ D │  (Ground)
       └───┘                                   └───┘
   ================================================================================


 */