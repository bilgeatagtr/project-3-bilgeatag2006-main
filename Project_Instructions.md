# Linked List Queue Project

## Overview

You will implement a **queue data structure using a linked list** instead of an array. This implementation will support the same operations as your CircularQueue but will grow dynamically without needing to resize.

After building the core queue functionality, you'll implement two advanced operations that manipulate the linked structure: **Reverse()** to flip the queue order, and **Interleave()** to rearrange elements by merging the front and back halves.

This project builds directly on your understanding of queues and introduces you to **linked data structures** - a fundamental concept in computer science where data elements are connected through references rather than stored in contiguous memory.

**Testing:** A `Program.cs` file with comprehensive tests is provided. Your implementation will be graded based on passing all tests in this file.

---

## How Linked Lists Differ from Arrays

### Array-Based Queue (CircularQueue)
Your CircularQueue stores elements in an array with fixed positions:
```
array: [A] [B] [C] [ ] [ ]
        ↑           ↑
      front       rear
```
- Elements occupy specific index positions
- Need to track indices and handle wraparound
- Must resize when capacity is exceeded
- Fast random access to any position

### Linked List Queue
A linked list connects elements through **references** (links):
```
front → [A|●] → [B|●] → [C|●] → null
                              ↑
                            rear
```
- Each element (node) contains data and a reference to the next node
- No indices - traverse by following links
- Grows dynamically (no resizing needed)
- Must traverse from front to reach later elements

**Key insight:** In linked lists, the "queue" isn't a container - it's a chain of nodes where each node knows about the next one.

---

## Understanding Nodes

A **node** is a building block that contains:
1. **Data** - the actual value stored (in our case, a string)
2. **Next** - a reference to the next node in the chain

Think of nodes like people holding hands in a line:
- Each person (node) holds a name (data)
- Each person holds the next person's hand (next reference)
- The last person's hand is free (next = null)

```
Node structure:
┌─────────────────┐
│ Data: "Alice"   │
│ Next: ●─────────┼──→ (next node)
└─────────────────┘
```

---

## Problem 1: Create the Node Class

Create a **nested class** called `Node` inside your LinkedListQueue class.

**Requirements:**
- The Node class should be private (only LinkedListQueue can use it)
- Each node needs to store a string value
- Each node needs to reference the next node in the chain
- The Node class should provide a way to create new nodes with initial data

**What you need to do:**
Create a simple class that serves as a building block for the linked list. Think of it as a container that holds both data and a link to the next container.

**Questions to guide your implementation:**
- What data type should the "next" reference be? (Hint: what type is a node itself?)
- Should Node's members be public or private? (Consider: who needs to access them?)
- Does Node need complex methods, or is it mainly just a data holder?
- Why is this class nested inside LinkedListQueue instead of being a separate class?

**Note on nested classes:**
```csharp
public class LinkedListQueue
{
    private class Node  // Nested inside LinkedListQueue
    {
        // Node members here
    }
    
    // LinkedListQueue members here
}
```

---

## Problem 2: Set Up LinkedListQueue Structure

Create the `LinkedListQueue` class with the instance variables needed to manage the linked list.

**Requirements:**
- The class needs to track where the queue begins and ends
- The class needs to know how many elements are in the queue

**What you need to do:**
Think about what information you need to manage a queue. You need to know where to add elements (the rear) and where to remove them (the front). You also need to track the count for efficiency.

**Questions to guide your implementation:**
- Why do you need references to both the front and the rear? Why not just track the front?
- What should these references point to when the queue is empty?
- How is this different from CircularQueue's instance variables?

---

## Problem 3: Implement the Constructor

Create a constructor that initializes an empty queue.

**Requirements:**
- Constructor takes no parameters (unlike CircularQueue which needed initial capacity)
- After construction, the queue should be empty and ready to use
- All queue operations should work correctly on a freshly constructed queue

**What you need to do:**
Initialize your instance variables to represent an empty queue. Think about what "empty" means for a linked list queue.

**Questions to guide your implementation:**
- What values should front and rear have when there are no nodes in the queue?
- What should count be for an empty queue?
- Why doesn't this constructor need a capacity parameter like CircularQueue did?

**Example:**
```csharp
LinkedListQueue queue = new LinkedListQueue();
// queue is now empty and ready to use
```

---

## Problem 4: Implement `GetCount()` and `IsEmpty()`

Create two simple query methods.

**Requirements:**
- `public int GetCount()` - returns the number of elements in the queue
- `public bool IsEmpty()` - returns true if queue has no elements, false otherwise

**What you need to do:**
These are straightforward accessor methods that provide information about the queue's current state.

**Questions to guide your implementation:**
- Which instance variable directly tells you how many elements are in the queue?
- What defines an "empty" queue - is it about the count, or about the node references, or both?
- Could you implement IsEmpty() without using the count variable? How?

**Example:**
```csharp
LinkedListQueue queue = new LinkedListQueue();
Console.WriteLine(queue.IsEmpty());    // true
Console.WriteLine(queue.GetCount());   // 0
```

---

## Problem 5: Implement `Enqueue()`

Create a method that adds a new element to the rear of the queue.

**Requirements:**
- Method signature: `public void Enqueue(string item)`
- After enqueue, the new item should be at the rear of the queue
- The queue should be one element larger
- All previously enqueued elements should remain in their original order

**What you need to do:**
You need to create a new node and connect it to the existing structure. The tricky part is that an empty queue and a non-empty queue need to be handled differently.

**Questions to guide your implementation:**
- When the queue is empty (front is null), what should front and rear point to after adding the first element?
- When the queue already has elements, how does the current rear node "know about" the new node you're adding?
- After linking the new node into the structure, what needs to happen to the rear reference?
- How is this different from CircularQueue's Enqueue? What checks don't you need anymore?

**Example:**
```csharp
LinkedListQueue queue = new LinkedListQueue();
queue.Enqueue("A");
queue.Enqueue("B");
queue.Enqueue("C");
// Queue is now: front → [A] → [B] → [C] → null
//                                    ↑
//                                  rear
```

---

## Problem 6: Implement `Dequeue()`

Create a method that removes and returns the element at the front of the queue.

**Requirements:**
- Method signature: `public string Dequeue()`
- If queue is empty, throw an `InvalidOperationException` with message: "Cannot dequeue from an empty queue"
- Return the data from the front element
- After dequeue, the next element should become the new front
- The queue should be one element smaller
- When the last element is removed, the queue should be properly empty

**What you need to do:**
You need to remove the front node from the chain and return its data. There's a special case when you're removing the very last element from the queue.

**Questions to guide your implementation:**
- How do you "remove" a node from a linked list? (Think about what keeps a node in the chain)
- If you move front to the next node, what happens to the old front node?
- When removing the last element, front becomes null. What should happen to rear?
- How can you return the data from a node that's about to be removed from the chain?

**Example:**
```csharp
LinkedListQueue queue = new LinkedListQueue();
queue.Enqueue("A");
queue.Enqueue("B");
queue.Enqueue("C");

string item = queue.Dequeue();  // Returns "A"
// Queue is now: front → [B] → [C] → null
```

---

## Problem 7: Implement `Peek()`

Create a method that returns the front element without removing it.

**Requirements:**
- Method signature: `public string Peek()`
- If queue is empty, throw an `InvalidOperationException` with message: "Cannot peek at an empty queue"
- Return the data from the front element
- The queue should remain completely unchanged

**What you need to do:**
This is simpler than Dequeue - you need to access the front element's data without modifying any part of the queue structure.

**Questions to guide your implementation:**
- What's the difference between this and Dequeue in terms of what changes?
- How do you access data from a node without removing the node?

**Example:**
```csharp
LinkedListQueue queue = new LinkedListQueue();
queue.Enqueue("A");
queue.Enqueue("B");

Console.WriteLine(queue.Peek());   // "A"
Console.WriteLine(queue.GetCount()); // 2 - nothing was removed
```

---

## Problem 8: Implement `Display()`

Create a method that returns a string representation of the entire queue.

**Requirements:**
- Method signature: `public string Display()`
- Return format: `"[item1, item2, item3]"` with square brackets and comma-space separation
- Return `"[]"` for an empty queue
- Elements should appear in order from front to rear

**What you need to do:**
You need to build a string that shows every element in the queue without modifying the queue itself. This requires visiting each node in sequence.

**Questions to guide your implementation:**
- How do you visit every node in a linked list without changing the structure?
- How do you know when you've seen all the nodes?
- How can you avoid adding a comma after the last element?
- What's different about building a string from a linked list versus from an array? (Think about how you access elements)

**Example:**
```csharp
LinkedListQueue queue = new LinkedListQueue();
queue.Enqueue("A");
queue.Enqueue("B");
queue.Enqueue("C");

Console.WriteLine(queue.Display());  // "[A, B, C]"
```

---

## Problem 9: Implement `Contains()`

Create a method that checks whether a specific item exists in the queue.

**Requirements:**
- Method signature: `public bool Contains(string item)`
- Return true if the item is found anywhere in the queue
- Return false if the item is not found or the queue is empty
- Use standard string equality (==) for comparison
- The queue should not be modified by this operation

**What you need to do:**
You need to check every element in the queue to see if any match the target item. This is similar to Display() in that you need to visit all nodes, but instead of building a string, you're looking for a match.

**Questions to guide your implementation:**
- How do you check every node without missing any or checking the same one twice?
- What should you return as soon as you find a matching element?
- What should you return if you reach the end of the list without finding a match?
- Does an empty queue contain anything?

**Example:**
```csharp
LinkedListQueue queue = new LinkedListQueue();
queue.Enqueue("A");
queue.Enqueue("B");
queue.Enqueue("C");

Console.WriteLine(queue.Contains("B"));  // true
Console.WriteLine(queue.Contains("X"));  // false
```

---

## Problem 10: Implement `Clear()`

Create a method that removes all elements from the queue.

**Requirements:**
- Method signature: `public void Clear()`
- After clearing, the queue should behave exactly like a newly constructed empty queue
- All subsequent operations should work correctly on the cleared queue

**What you need to do:**
You need to return the queue to its initial empty state. Think about what an empty queue looks like when it's first constructed.

**Questions to guide your implementation:**
- What were the values of front, rear, and count when the queue was first created?
- Do you need to manually "delete" all the nodes, or does something handle that automatically?
- After clearing, should you be able to enqueue new elements normally?

**Example:**
```csharp
LinkedListQueue queue = new LinkedListQueue();
queue.Enqueue("A");
queue.Enqueue("B");
queue.Enqueue("C");

queue.Clear();
Console.WriteLine(queue.Display());  // "[]"
Console.WriteLine(queue.GetCount()); // 0
```

---

## Problem 11: Implement `GetCapacity()`

Create a method that reports the queue's capacity.

**Requirements:**
- Method signature: `public int GetCapacity()`
- Should indicate that linked lists can grow without a fixed limit
- This method exists to maintain the same interface as CircularQueue

**What you need to do:**
Linked lists don't have a predetermined capacity - they grow as needed until memory runs out. Choose a return value that conveys "effectively unlimited."

**Questions to guide your implementation:**
- What's the largest int value available in C#?
- Why might we want this method even though it doesn't really apply to linked lists?

---

## Problem 12: Implement `IsFull()`

Create a method that checks if the queue is full.

**Requirements:**
- Method signature: `public bool IsFull()`
- Should reflect that linked lists don't have a fixed capacity
- This method exists to maintain the same interface as CircularQueue

**What you need to do:**
Consider whether a linked list queue can ever be "full" in the same way an array-based queue can be full.

**Questions to guide your implementation:**
- When is an array-based queue full? Does that same condition apply to linked lists?
- What boolean value best represents "never full"?

---

## Understanding Linked List Reversal

Before implementing Reverse(), understand what it means to reverse a linked list.

**Original list:**
```
front → [A] → [B] → [C] → [D] → null
                           ↑
                         rear
```

**After reversing:**
```
front → [D] → [C] → [B] → [A] → null
                           ↑
                         rear
```

The data doesn't move - instead, you **flip all the arrows**:
```
Before: A → B → C → D → null
After:  A ← B ← C ← D    null ← front
        ↑              ↑
       rear          old front (becomes new front)
```

This is done by traversing the list and reversing each node's `next` reference.

---

## Problem 13: Implement `Reverse()`

Create a method that reverses the queue order in-place.

**Requirements:**
- Method signature: `public void Reverse()`
- After reversing, dequeue should return elements in the opposite order from how they were enqueued
- The operation should modify the existing node structure, not create new nodes
- Empty queues and single-element queues should remain valid after reversal
- The queue should still function correctly for all operations after reversal

**What you need to do:**
Reversing a linked list means making all the arrows point backward. The fundamental challenge is: if you break a link to reverse it, how do you avoid losing the rest of the list?

This is a classic problem with a well-known pattern. You'll need to work with multiple references as you traverse the list, carefully managing what each one points to.

**Questions to guide your implementation:**
- If you reverse node A's arrow (make it point backward), how do you still reach node B?
- What information do you need to remember before you can safely reverse a link?
- After reversing all the arrows, what should front and rear point to?
- What happens if you call Reverse() twice in a row? Can you trace through why?
- Why would empty and single-element queues be special cases?

**Hint for the core pattern:**
Think about walking through the list while carrying information about where you've been and where you're going. Most linked list reversal algorithms use three "moving parts" to accomplish this.

**Example:**
```csharp
LinkedListQueue queue = new LinkedListQueue();
queue.Enqueue("A");
queue.Enqueue("B");
queue.Enqueue("C");
queue.Enqueue("D");

Console.WriteLine(queue.Display());  // "[A, B, C, D]"

queue.Reverse();

Console.WriteLine(queue.Display());  // "[D, C, B, A]"
Console.WriteLine(queue.Dequeue());  // "D" - front is now D
```

---

## Understanding Interleave

Interleave rearranges the queue by alternating elements from the first half and second half.

**Example with even count:**
```
Before: [1, 2, 3, 4, 5, 6]
Split into: [1, 2, 3] and [4, 5, 6]
After:  [1, 4, 2, 5, 3, 6]
         ↑  ↑  ↑  ↑  ↑  ↑
        1st 2nd 1st 2nd 1st 2nd
```

**Example with odd count:**
```
Before: [A, B, C, D, E]
Split into: [A, B] and [C, D, E]
After:  [A, C, B, D, E]
         ↑  ↑  ↑  ↑  ↑
        1st 2nd 1st 2nd 2nd
```

When the count is odd, the second half gets the extra element and it appears at the end.

---

## Problem 14: Implement `Interleave()`

Create a method that interleaves the first and second halves of the queue.

**Requirements:**
- Method signature: `public void Interleave()`
- Rearrange elements by alternating between the first half and second half
- Example: [1,2,3,4,5,6] becomes [1,4,2,5,3,6]
- With odd counts, the second half has one extra element which appears at the end
- Empty queues and single-element queues should remain valid after interleaving
- The operation should rearrange existing nodes, not create copies
- All queue operations should still work correctly afterward

**What you need to do:**
Interleaving requires conceptually splitting the queue into two halves, then weaving them back together. The challenge is managing the node connections during this process.

Think about this in phases: first you need to separate the list into two independent lists, then you need to merge them back together in an alternating pattern.

**Questions to guide your implementation:**
- How do you "split" a linked list into two separate lists? What makes them separate?
- With count=6, where exactly is the split point? What about count=5?
- Once you have two separate lists, how do you merge them by alternating?
- How do you keep track of which list to take from next?
- What happens if one list runs out of nodes before the other?
- After merging, what should front and rear point to?
- How do you ensure the reconstructed list is properly terminated?

**Conceptual approach:**
The operation has three distinct phases: finding where to split, actually splitting into two lists, and merging them back together. Each phase has its own challenges to think through.

**Example:**
```csharp
LinkedListQueue queue = new LinkedListQueue();
queue.Enqueue("1");
queue.Enqueue("2");
queue.Enqueue("3");
queue.Enqueue("4");
queue.Enqueue("5");
queue.Enqueue("6");

Console.WriteLine(queue.Display());  // "[1, 2, 3, 4, 5, 6]"

queue.Interleave();

Console.WriteLine(queue.Display());  // "[1, 4, 2, 5, 3, 6]"
```

---

## Complete Example

Here's how your linked list queue should work when all methods are implemented:

```csharp
// Create a queue
LinkedListQueue queue = new LinkedListQueue();

// Add elements
queue.Enqueue("Alice");
queue.Enqueue("Bob");
queue.Enqueue("Carol");
queue.Enqueue("Dave");
queue.Enqueue("Eve");
queue.Enqueue("Frank");

Console.WriteLine(queue.Display());  
// "[Alice, Bob, Carol, Dave, Eve, Frank]"

// Try reverse
queue.Reverse();
Console.WriteLine(queue.Display());  
// "[Frank, Eve, Dave, Carol, Bob, Alice]"

// Reverse back
queue.Reverse();
Console.WriteLine(queue.Display());  
// "[Alice, Bob, Carol, Dave, Eve, Frank]"

// Try interleave
queue.Interleave();
Console.WriteLine(queue.Display());  
// "[Alice, Dave, Bob, Eve, Carol, Frank]"

// Regular queue operations still work
Console.WriteLine(queue.Dequeue());  // "Alice"
queue.Enqueue("George");
Console.WriteLine(queue.Display());  
// "[Dave, Bob, Eve, Carol, Frank, George]"
```

---

## Deliverables

Submit one file:
- **`LinkedListQueue.cs`** - Contains the LinkedListQueue class with nested Node class

---

## Testing Your Implementation

A comprehensive test file (`Program.cs`) is provided with Debug.Assert statements for each problem. The test file includes:

- **Basic operation tests**: Constructor, Enqueue, Dequeue, Peek, etc.
- **Edge case tests**: Empty queues, single elements, boundary conditions
- **Reverse tests**: Verifies reversal works correctly for various queue sizes
- **Interleave tests**: Checks both even and odd element counts
- **Integration tests**: Combined operations to verify everything works together

**How to use the test file:**
1. Implement each problem in order (1-14)
2. Run the tests after completing each problem
3. If a test fails, the Debug.Assert will show which requirement isn't met
4. Fix your implementation and test again

**Test organization:**
- Each problem has its own test section clearly labeled
- Tests build on previous problems
- Output shows ✓ for each passed test section
- Failed assertions will stop execution and show an error message

**Your grade will be based on how many tests pass in the provided Program.cs file.**

---

## Extension Challenges (Optional)

If you finish early and want to explore more linked list operations:

1. **GetNthFromRear(int n)**: Return the nth element from the rear without reversing
   - Learn the "two-pointer with k-step gap" technique
   - Can you do it in one pass through the list?

2. **RemoveAll(string item)**: Remove all occurrences of a specific item
   - Practice maintaining links while removing nodes mid-traversal
   - Handle consecutive matches, matches at front/rear, removing everything

3. **IsPalindrome()**: Check if the queue reads the same forwards and backwards
   - Multiple approaches: use a stack, find middle and compare, reverse and compare
   - Can you do it without modifying the original queue?

4. **Split(int position)**: Split into two queues at a given position
   - Return a new queue containing elements from position onward
   - Remove those elements from the original queue
   - Both queues must be valid after the split

5. **Rotate(int k)**: Rotate the queue k positions
   - Example: Rotate([A,B,C,D,E], 2) → [D,E,A,B,C]
   - Handle k greater than count (hint: use modulo)

6. **Merge(LinkedListQueue other)**: Merge another queue into this one
   - Efficiently combine two queues
   - Consider: append to end, or interleave?

---

## Tips for Success

**Working with Linked Lists:**
- Draw pictures! Visualize the nodes and arrows on paper before coding
- Use meaningful variable names (current, prev, next) to track your position
- Always ask: "What if the queue is empty?" or "What if there's only one element?"
- When in doubt, trace through your algorithm step-by-step on paper with a small example

**Common Pitfalls:**
- Losing nodes: Always save `next` before breaking links
- Null reference errors: Check if a node is null before accessing its properties
- Forgetting to update rear: When you remove the last element or reverse, rear must change
- Off-by-one errors: Be careful when counting or finding the middle

**Debugging Strategies:**
- Add Display() calls after each step to see what's happening
- Test with very small examples first (empty, 1 element, 2 elements)
- Verify that Dequeue/Enqueue still work after Reverse/Interleave
- Use Debug.Assert to check your assumptions

**General Advice:**
- Implement methods in the order presented - later problems build on earlier ones
- Test each method thoroughly before moving to the next
- Don't copy code from the internet - understanding is more valuable than finishing fast
- If stuck, review the questions and hints in each problem description
- Ask yourself: "What would happen if..." and trace through the logic

---

## Conceptual Understanding Check

After completing this project, you should be able to answer:

1. **Why use a linked list instead of an array?**
   - When is dynamic growth more important than fast random access?
   - What are the tradeoffs in memory usage and performance?

2. **How does traversal work?**
   - Why must you start at front and follow next references?
   - Why can't you directly access the 5th element like array[4]?

3. **Why is reversing different from an array?**
   - In an array, you swap values: array[i] ↔ array[n-i]
   - In a linked list, you flip arrows - why?

4. **What makes a linked list a "queue"?**
   - Is it the nodes themselves, or how you use them?
   - What enforces FIFO order if anyone could access any node?

5. **Memory considerations:**
   - When is a node's memory freed?
   - Why don't you need to explicitly delete nodes in C#?
   - How much memory overhead does each node add compared to array elements?

Understanding these concepts will help you think about data structures more deeply and choose the right tool for each situation.

