using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== LinkedListQueue Test Suite ===\n");

        // Problem 1-3: Constructor and Basic Setup
        TestConstructorAndBasics();

        // Problem 4: GetCount and IsEmpty
        TestCountAndEmpty();

        // Problem 5: Enqueue
        TestEnqueue();

        // Problem 6: Dequeue
        TestDequeue();

        // Problem 7: Peek
        TestPeek();

        // Problem 8: Display
        TestDisplay();

        // Problem 9: Contains
        TestContains();

        // Problem 10: Clear
        TestClear();

        // Problems 11-12: GetCapacity and IsFull
        TestCapacityAndFull();

        // Problem 13: Reverse
        TestReverse();

        // Problem 14: Interleave
        TestInterleave();

        // Integration tests
        TestCombinedOperations();

        Console.WriteLine("\n=== All Tests Passed! ===");
    }

    static void TestConstructorAndBasics()
    {
        Console.WriteLine("Testing Constructor and Basic Setup...");

        // Test: Constructor creates empty queue
        LinkedListQueue queue = new LinkedListQueue();
        Debug.Assert(queue != null, "Constructor should create a queue object");

        Console.WriteLine("  ✓ Constructor works");
    }

    static void TestCountAndEmpty()
    {
        Console.WriteLine("\nTesting GetCount() and IsEmpty()...");

        LinkedListQueue queue = new LinkedListQueue();

        // Test: Empty queue returns count 0
        Debug.Assert(queue.GetCount() == 0, "Empty queue should have count 0");

        // Test: Empty queue returns IsEmpty true
        Debug.Assert(queue.IsEmpty() == true, "Empty queue should return IsEmpty() = true");

        Console.WriteLine("  ✓ GetCount() and IsEmpty() work");
    }

    static void TestEnqueue()
    {
        Console.WriteLine("\nTesting Enqueue()...");

        LinkedListQueue queue = new LinkedListQueue();

        // Test: Enqueue to empty queue
        queue.Enqueue("First");
        Debug.Assert(queue.GetCount() == 1, "After first enqueue, count should be 1");
        Debug.Assert(!queue.IsEmpty(), "After enqueue, queue should not be empty");

        // Test: Enqueue multiple items
        queue.Enqueue("Second");
        queue.Enqueue("Third");
        Debug.Assert(queue.GetCount() == 3, "After three enqueues, count should be 3");

        // Test: Many enqueues (no capacity limit)
        for (int i = 0; i < 100; i++)
        {
            queue.Enqueue("Item" + i);
        }
        Debug.Assert(queue.GetCount() == 103, "Should handle many enqueues without capacity issues");

        Console.WriteLine("  ✓ Enqueue() works");
    }

    static void TestDequeue()
    {
        Console.WriteLine("\nTesting Dequeue()...");

        LinkedListQueue queue = new LinkedListQueue();

        // Test: Dequeue from empty queue should throw
        try
        {
            queue.Dequeue();
            Debug.Assert(false, "Dequeue from empty queue should throw InvalidOperationException");
        }
        catch (InvalidOperationException)
        {
            // Expected
        }

        // Test: Dequeue returns items in FIFO order
        queue.Enqueue("First");
        queue.Enqueue("Second");
        queue.Enqueue("Third");

        string item1 = queue.Dequeue();
        Debug.Assert(item1 == "First", "First dequeue should return 'First'");
        Debug.Assert(queue.GetCount() == 2, "After one dequeue, count should be 2");

        string item2 = queue.Dequeue();
        Debug.Assert(item2 == "Second", "Second dequeue should return 'Second'");

        string item3 = queue.Dequeue();
        Debug.Assert(item3 == "Third", "Third dequeue should return 'Third'");

        // Test: Queue is empty after all dequeues
        Debug.Assert(queue.IsEmpty(), "Queue should be empty after all items dequeued");

        // Test: Dequeue from newly empty queue should throw
        try
        {
            queue.Dequeue();
            Debug.Assert(false, "Dequeue from empty queue should throw InvalidOperationException");
        }
        catch (InvalidOperationException)
        {
            // Expected
        }

        Console.WriteLine("  ✓ Dequeue() works");
    }

    static void TestPeek()
    {
        Console.WriteLine("\nTesting Peek()...");

        LinkedListQueue queue = new LinkedListQueue();

        // Test: Peek at empty queue should throw
        try
        {
            queue.Peek();
            Debug.Assert(false, "Peek at empty queue should throw InvalidOperationException");
        }
        catch (InvalidOperationException)
        {
            // Expected
        }

        // Test: Peek returns front without removing
        queue.Enqueue("First");
        queue.Enqueue("Second");

        string peeked = queue.Peek();
        Debug.Assert(peeked == "First", "Peek should return 'First'");
        Debug.Assert(queue.GetCount() == 2, "Peek should not change count");

        string peeked2 = queue.Peek();
        Debug.Assert(peeked2 == "First", "Second peek should still return 'First'");

        Console.WriteLine("  ✓ Peek() works");
    }

    static void TestDisplay()
    {
        Console.WriteLine("\nTesting Display()...");

        LinkedListQueue queue = new LinkedListQueue();

        // Test: Empty queue displays as []
        string display1 = queue.Display();
        Debug.Assert(display1 == "[]", "Empty queue should display as '[]'");

        // Test: Single element
        queue.Enqueue("A");
        string display2 = queue.Display();
        Debug.Assert(display2 == "[A]", "Single element should display as '[A]'");

        // Test: Multiple elements
        queue.Enqueue("B");
        queue.Enqueue("C");
        string display3 = queue.Display();
        Debug.Assert(display3 == "[A, B, C]", "Multiple elements should display as '[A, B, C]'");

        Console.WriteLine("  ✓ Display() works");
    }

    static void TestContains()
    {
        Console.WriteLine("\nTesting Contains()...");

        LinkedListQueue queue = new LinkedListQueue();

        // Test: Empty queue contains nothing
        Debug.Assert(!queue.Contains("A"), "Empty queue should not contain 'A'");

        // Test: Contains existing items
        queue.Enqueue("A");
        queue.Enqueue("B");
        queue.Enqueue("C");

        Debug.Assert(queue.Contains("A"), "Queue should contain 'A'");
        Debug.Assert(queue.Contains("B"), "Queue should contain 'B'");
        Debug.Assert(queue.Contains("C"), "Queue should contain 'C'");

        // Test: Does not contain non-existing items
        Debug.Assert(!queue.Contains("D"), "Queue should not contain 'D'");
        Debug.Assert(!queue.Contains("X"), "Queue should not contain 'X'");

        Console.WriteLine("  ✓ Contains() works");
    }

    static void TestClear()
    {
        Console.WriteLine("\nTesting Clear()...");

        LinkedListQueue queue = new LinkedListQueue();

        // Test: Clear empty queue
        queue.Clear();
        Debug.Assert(queue.IsEmpty(), "Clear on empty queue should work");

        // Test: Clear non-empty queue
        queue.Enqueue("A");
        queue.Enqueue("B");
        queue.Enqueue("C");

        queue.Clear();
        Debug.Assert(queue.IsEmpty(), "After clear, queue should be empty");
        Debug.Assert(queue.GetCount() == 0, "After clear, count should be 0");
        Debug.Assert(queue.Display() == "[]", "After clear, display should show []");

        // Test: Can use queue normally after clear
        queue.Enqueue("X");
        Debug.Assert(queue.GetCount() == 1, "Can enqueue after clear");

        Console.WriteLine("  ✓ Clear() works");
    }

    static void TestCapacityAndFull()
    {
        Console.WriteLine("\nTesting GetCapacity() and IsFull()...");

        LinkedListQueue queue = new LinkedListQueue();

        // Test: Capacity is effectively unlimited
        Debug.Assert(queue.GetCapacity() == int.MaxValue, 
            "GetCapacity should return int.MaxValue for linked list");

        // Test: Never full
        Debug.Assert(!queue.IsFull(), "Empty linked list queue should not be full");

        for (int i = 0; i < 1000; i++)
        {
            queue.Enqueue("Item" + i);
        }
        Debug.Assert(!queue.IsFull(), "Even with many items, linked list should not be full");

        Console.WriteLine("  ✓ GetCapacity() and IsFull() work");
    }

    static void TestReverse()
    {
        Console.WriteLine("\nTesting Reverse()...");

        // Test: Reverse empty queue
        LinkedListQueue empty = new LinkedListQueue();
        empty.Reverse();
        Debug.Assert(empty.IsEmpty(), "Reversing empty queue should remain empty");

        // Test: Reverse single element
        LinkedListQueue single = new LinkedListQueue();
        single.Enqueue("A");
        single.Reverse();
        Debug.Assert(single.Display() == "[A]", "Reversing single element should remain [A]");

        // Test: Reverse two elements
        LinkedListQueue two = new LinkedListQueue();
        two.Enqueue("A");
        two.Enqueue("B");
        two.Reverse();
        Debug.Assert(two.Display() == "[B, A]", "Reversing [A, B] should give [B, A]");

        // Test: Reverse multiple elements
        LinkedListQueue multi = new LinkedListQueue();
        multi.Enqueue("A");
        multi.Enqueue("B");
        multi.Enqueue("C");
        multi.Enqueue("D");
        multi.Enqueue("E");

        multi.Reverse();
        Debug.Assert(multi.Display() == "[E, D, C, B, A]", 
            "Reversing [A, B, C, D, E] should give [E, D, C, B, A]");

        // Test: Double reverse returns to original
        multi.Reverse();
        Debug.Assert(multi.Display() == "[A, B, C, D, E]", 
            "Double reverse should return to original order");

        // Test: Dequeue works correctly after reverse
        multi.Reverse();
        string first = multi.Dequeue();
        Debug.Assert(first == "E", "After reverse, dequeue should return E (was last)");

        // Test: Count unchanged after reverse
        LinkedListQueue countTest = new LinkedListQueue();
        countTest.Enqueue("1");
        countTest.Enqueue("2");
        countTest.Enqueue("3");
        int beforeCount = countTest.GetCount();
        countTest.Reverse();
        Debug.Assert(countTest.GetCount() == beforeCount, 
            "Count should not change after reverse");

        Console.WriteLine("  ✓ Reverse() works");
    }

    static void TestInterleave()
    {
        Console.WriteLine("\nTesting Interleave()...");

        // Test: Interleave empty queue
        LinkedListQueue empty = new LinkedListQueue();
        empty.Interleave();
        Debug.Assert(empty.IsEmpty(), "Interleaving empty queue should remain empty");

        // Test: Interleave single element
        LinkedListQueue single = new LinkedListQueue();
        single.Enqueue("A");
        single.Interleave();
        Debug.Assert(single.Display() == "[A]", "Interleaving single element should remain [A]");

        // Test: Interleave two elements
        LinkedListQueue two = new LinkedListQueue();
        two.Enqueue("A");
        two.Enqueue("B");
        two.Interleave();
        Debug.Assert(two.Display() == "[A, B]", "Interleaving [A, B] should give [A, B]");

        // Test: Interleave even count (6 elements)
        LinkedListQueue even = new LinkedListQueue();
        even.Enqueue("1");
        even.Enqueue("2");
        even.Enqueue("3");
        even.Enqueue("4");
        even.Enqueue("5");
        even.Enqueue("6");

        even.Interleave();
        Debug.Assert(even.Display() == "[1, 4, 2, 5, 3, 6]", 
            "Interleaving [1,2,3,4,5,6] should give [1,4,2,5,3,6]");

        // Test: Interleave odd count (5 elements)
        LinkedListQueue odd = new LinkedListQueue();
        odd.Enqueue("A");
        odd.Enqueue("B");
        odd.Enqueue("C");
        odd.Enqueue("D");
        odd.Enqueue("E");

        odd.Interleave();
        Debug.Assert(odd.Display() == "[A, C, B, D, E]", 
            "Interleaving [A,B,C,D,E] should give [A,C,B,D,E]");

        // Test: Count unchanged after interleave
        LinkedListQueue countTest = new LinkedListQueue();
        for (int i = 0; i < 8; i++)
        {
            countTest.Enqueue(i.ToString());
        }
        int beforeCount = countTest.GetCount();
        countTest.Interleave();
        Debug.Assert(countTest.GetCount() == beforeCount, 
            "Count should not change after interleave");

        // Test: Dequeue works correctly after interleave
        LinkedListQueue dequeueTest = new LinkedListQueue();
        dequeueTest.Enqueue("1");
        dequeueTest.Enqueue("2");
        dequeueTest.Enqueue("3");
        dequeueTest.Enqueue("4");
        dequeueTest.Interleave();
        string first = dequeueTest.Dequeue();
        Debug.Assert(first == "1", "After interleave, first element should still be dequeueab le");

        Console.WriteLine("  ✓ Interleave() works");
    }

    static void TestCombinedOperations()
    {
        Console.WriteLine("\nTesting Combined Operations...");

        LinkedListQueue queue = new LinkedListQueue();

        // Build a queue
        for (int i = 1; i <= 8; i++)
        {
            queue.Enqueue(i.ToString());
        }

        // Interleave, then reverse, then interleave again
        queue.Interleave();
        queue.Reverse();
        queue.Interleave();

        // Verify queue still behaves correctly
        Debug.Assert(queue.GetCount() == 8, "Count should still be 8");
        Debug.Assert(!queue.IsEmpty(), "Queue should not be empty");

        // Dequeue should work
        string item = queue.Dequeue();
        Debug.Assert(queue.GetCount() == 7, "After dequeue, count should be 7");

        // Enqueue should work
        queue.Enqueue("NEW");
        Debug.Assert(queue.GetCount() == 8, "After enqueue, count should be 8");

        // Clear and verify
        queue.Clear();
        Debug.Assert(queue.IsEmpty(), "After clear, should be empty");

        // Reverse and interleave on empty should work
        queue.Reverse();
        queue.Interleave();
        Debug.Assert(queue.IsEmpty(), "Operations on empty queue should keep it empty");

        Console.WriteLine("  ✓ Combined operations work");
    }
}