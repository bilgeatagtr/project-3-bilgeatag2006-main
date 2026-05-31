[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/F-wsjvhp)
## Project 3: Linked List Queue

Build a dynamically sized queue backed by a singly linked list. You will create the **LinkedListQueue** class (with a nested `Node`) and implement fourteen operations that go beyond the array-based queue from Project 2. All functional requirements and conceptual explanations live in `Project_Instructions.md`, while automated tests are provided in `proj-3/Program.cs`.

### Folder structure
```
proj-3/
├── LinkedListQueue.cs      (you create this)
├── Program.cs              (test file provided)
└── proj-3.csproj
Project_Instructions.md
```

### What you will do
Work through the linked-list queue problems sequentially, verifying each step with the supplied test suite:

1. Read `Project_Instructions.md` thoroughly to understand linked nodes, queue invariants, Reverse, and Interleave.
2. Create `proj-3/LinkedListQueue.cs` and define the `LinkedListQueue` class plus its private nested `Node`.
3. Implement the required methods in order:
   - P1: `Node` class
   - P2: queue fields (`front`, `rear`, `count`)
   - P3: constructor for an empty queue
   - P4: `GetCount()`, `IsEmpty()`
   - P5: `Enqueue(string item)`
   - P6: `Dequeue()` with `InvalidOperationException` on empty
   - P7: `Peek()` with empty-queue guard
   - P8: `Display()` returning `[item1, item2, ...]`
   - P9: `Contains(string item)`
   - P10: `Clear()`
   - P11: `GetCapacity()` → `int.MaxValue`
   - P12: `IsFull()` → always false
   - P13: `Reverse()` (in-place pointer reversal)
   - P14: `Interleave()` (split front/back halves and merge alternately)
4. Run the provided tests frequently. From the repository root:
   ```bash
   dotnet run --project proj-3
   ```
   The console output prints ✓ markers per test section; failed `Debug.Assert` calls pinpoint unmet requirements.
5. Continue iterating until every test section passes without assertions.

- Keep all implementation work inside `proj-3/LinkedListQueue.cs` so it compiles with `proj-3.csproj`.
- Follow the problem order—the later algorithms (Reverse, Interleave) assume earlier fundamentals are correct.
- Use the testing output to diagnose regressions after each change.

## Workflows

### Option A: Clone with Git and work locally
1. Install the .NET 9 SDK, Git, and a preferred editor (VS Code works well).
2. Clone your repository and open it:
   ```bash
   git clone <your-repo-url>
   cd <your-repo-folder>
   ```
3. Read `Project_Instructions.md` end-to-end so you understand linked node operations and required method behavior.
4. Implement `proj-3/LinkedListQueue.cs`, solving Problems 1–14 sequentially.
5. Test from the repository root whenever you finish a problem block:
   ```bash
   dotnet run --project proj-3
   ```
6. Commit and push once all tests pass:
   ```bash
   git add proj-3/LinkedListQueue.cs
   git commit -m "Complete Project 3: Linked List Queue"
   git push origin main
   ```

### Option B: Download ZIP, work locally, then paste into GitHub
1. Download the repository ZIP from GitHub and extract it locally.
2. Open the folder in your editor and carefully read `Project_Instructions.md`.
3. Implement and test inside `proj-3/`:
   ```bash
   cd proj-3
   dotnet run
   # Implement LinkedListQueue.cs and verify every Debug.Assert passes
   ```
4. When satisfied, upload `proj-3/LinkedListQueue.cs` through GitHub's web editor:
   - Navigate to the `proj-3/` directory
   - Click "Add file" → "Create new file"
   - Paste your final `LinkedListQueue` implementation and commit

## Running and building
- From inside `proj-3/`: `dotnet run`
- From the repository root: `dotnet run --project proj-3`
- Optional sanity check: `dotnet build --project proj-3`

## What to submit
- Ensure `proj-3/LinkedListQueue.cs` exists, compiles, and contains working implementations for Problems 1–14.
- Confirm `dotnet run --project proj-3` completes with "=== All Tests Passed! ===".
- Push your updates so the grader can run the same test suite.

## Project Overview

### Project 3: Linked List Queue
- Focus: Rebuilding your queue using linked nodes instead of arrays, enabling dynamic growth without manual resizing.
- Key concepts:
  - Designing a private nested `Node` class and maintaining `front`/`rear` pointers safely
  - Implementing standard queue APIs plus utility helpers (`Display`, `Contains`, `Clear`)
  - Preserving a consistent interface with capacity-related methods for parity with CircularQueue
  - Practicing pointer manipulation through `Reverse()` and `Interleave()` without allocating new nodes
- Success criteria: All automated tests in `proj-3/Program.cs` pass, demonstrating correct FIFO behavior, helper queries, and advanced list transformations.
