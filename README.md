# C# DSA Journey

My C# learning and DSA problem-solving journey — from core language basics to data structures and algorithms.

## Goals

- Learn core C# (syntax, OOP, collections, generics, exception handling)
- Build small console projects to apply concepts
- Solve DSA problems consistently
- Improve problem-solving skills

## Repository Structure

```
csharp-dsa-journey/
├── CSharpDSAJourney.slnx          # Solution file
├── src/
│   ├── CSharpBasics/              # Core C# concepts demo
│   │   └── Program.cs
│   ├── DSAProblems/               # Data structures & algorithms
│   │   ├── DataStructures/
│   │   │   ├── LinkedList.cs      # Singly Linked List
│   │   │   ├── StackAndQueue.cs   # Stack (array-based), Queue (two-stack)
│   │   │   └── BinarySearchTree.cs
│   │   ├── Algorithms/
│   │   │   ├── Sorting.cs         # Bubble, Selection, Insertion, Merge, Quick
│   │   │   └── Searching.cs       # Linear, Binary (iterative & recursive)
│   │   └── Program.cs
│   └── Projects/                  # Small console projects
│       └── Program.cs             # Console Calculator
└── README.md
```

## Topics Covered

### Core C# (CSharpBasics)
| Topic | Description |
|---|---|
| Variables & Types | `int`, `double`, `bool`, `char`, `string` |
| Control Flow | `for`, `while`, `if/else` |
| Arrays | Sorting, indexing, slicing |
| Methods | Recursion, static helpers |
| OOP | Classes, inheritance, polymorphism (`virtual`/`override`) |
| Collections | `List<T>`, `Dictionary<K,V>` |
| Exception Handling | `try/catch/finally`, custom messages |

### Data Structures (DSAProblems)
| Structure | Operations |
|---|---|
| Singly Linked List | AddFirst, AddLast, Remove, Contains, Reverse |
| Stack | Push, Pop, Peek (array-backed, auto-resize) |
| Queue | Enqueue, Dequeue, Peek (two-stack implementation) |
| Binary Search Tree | Insert, Search, InOrder, PreOrder, Height |

### Algorithms (DSAProblems)
| Algorithm | Type | Complexity |
|---|---|---|
| Bubble Sort | Sorting | O(n²) |
| Selection Sort | Sorting | O(n²) |
| Insertion Sort | Sorting | O(n²) |
| Merge Sort | Sorting | O(n log n) |
| Quick Sort | Sorting | O(n log n) avg |
| Linear Search | Searching | O(n) |
| Binary Search | Searching | O(log n) |

### Projects
| Project | Description |
|---|---|
| Console Calculator | Supports `+`, `-`, `*`, `/`, `%`, `^` with history |

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)

## How to Run

```bash
# Run C# Basics demo
dotnet run --project src/CSharpBasics

# Run DSA Problems demo
dotnet run --project src/DSAProblems

# Run Console Calculator (interactive)
dotnet run --project src/Projects

# Build everything
dotnet build CSharpDSAJourney.slnx
```

## Progress

- [x] Core C# basics
- [x] Linked Lists
- [x] Stack and Queue
- [x] Binary Search Tree
- [x] Sorting algorithms (Bubble, Selection, Insertion, Merge, Quick)
- [x] Searching algorithms (Linear, Binary)
- [x] Console Calculator project
- [ ] Graph traversal (BFS, DFS)
- [ ] Dynamic Programming basics
- [ ] More LeetCode-style problems
