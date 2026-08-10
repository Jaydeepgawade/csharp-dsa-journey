using DSAProblems.DataStructures;
using DSAProblems.Algorithms;

Console.WriteLine("=== DSA Problems Journey ===\n");

// ---- Linked List ----
Console.WriteLine("--- Singly Linked List ---");
var list = new SinglyLinkedList<int>();
list.AddLast(1); list.AddLast(2); list.AddLast(3); list.AddLast(4); list.AddLast(5);
Console.WriteLine($"List: {list}");
list.Remove(3);
Console.WriteLine($"After removing 3: {list}");
Console.WriteLine($"Contains 2: {list.Contains(2)}, Contains 3: {list.Contains(3)}");
list.Reverse();
Console.WriteLine($"Reversed: {list}");

// ---- Stack ----
Console.WriteLine("\n--- Stack ---");
var stack = new MyStack<int>();
stack.Push(10); stack.Push(20); stack.Push(30);
Console.WriteLine($"Peek: {stack.Peek()}, Count: {stack.Count}");
Console.WriteLine($"Pop: {stack.Pop()}, Pop: {stack.Pop()}");
Console.WriteLine($"Count after pops: {stack.Count}");

// ---- Queue ----
Console.WriteLine("\n--- Queue ---");
var queue = new MyQueue<string>();
queue.Enqueue("First"); queue.Enqueue("Second"); queue.Enqueue("Third");
Console.WriteLine($"Peek: {queue.Peek()}, Count: {queue.Count}");
Console.WriteLine($"Dequeue: {queue.Dequeue()}, Dequeue: {queue.Dequeue()}");
Console.WriteLine($"Count after dequeues: {queue.Count}");

// ---- Binary Search Tree ----
Console.WriteLine("\n--- Binary Search Tree ---");
var bst = new BinarySearchTree();
int[] bstValues = { 50, 30, 70, 20, 40, 60, 80 };
foreach (int v in bstValues) bst.Insert(v);
Console.WriteLine($"In-Order (sorted): [{string.Join(", ", bst.InOrder())}]");
Console.WriteLine($"Pre-Order: [{string.Join(", ", bst.PreOrder())}]");
Console.WriteLine($"Height: {bst.Height()}");
Console.WriteLine($"Search 40: {bst.Search(40)}, Search 99: {bst.Search(99)}");

// ---- Sorting ----
Console.WriteLine("\n--- Sorting Algorithms ---");
int[] unsorted = { 64, 34, 25, 12, 22, 11, 90 };
Console.WriteLine($"Original:   [{string.Join(", ", unsorted)}]");
Console.WriteLine($"Bubble:     [{string.Join(", ", SortingAlgorithms.BubbleSort(unsorted))}]");
Console.WriteLine($"Selection:  [{string.Join(", ", SortingAlgorithms.SelectionSort(unsorted))}]");
Console.WriteLine($"Insertion:  [{string.Join(", ", SortingAlgorithms.InsertionSort(unsorted))}]");
Console.WriteLine($"Merge:      [{string.Join(", ", SortingAlgorithms.MergeSort(unsorted))}]");
Console.WriteLine($"Quick:      [{string.Join(", ", SortingAlgorithms.QuickSort(unsorted))}]");

// ---- Searching ----
Console.WriteLine("\n--- Searching Algorithms ---");
int[] sorted = { 2, 5, 8, 12, 16, 23, 38, 56, 72, 91 };
Console.WriteLine($"Array: [{string.Join(", ", sorted)}]");
Console.WriteLine($"Linear search for 23: index {SearchingAlgorithms.LinearSearch(sorted, 23)}");
Console.WriteLine($"Binary search for 56: index {SearchingAlgorithms.BinarySearch(sorted, 56)}");
Console.WriteLine($"Binary search (recursive) for 12: index {SearchingAlgorithms.BinarySearchRecursive(sorted, 12)}");
Console.WriteLine($"Search for 99 (not found): index {SearchingAlgorithms.BinarySearch(sorted, 99)}");

Console.WriteLine("\n=== DSA Problems Complete ===");
