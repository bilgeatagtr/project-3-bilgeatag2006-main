## PROJECT 3 PROCEDURES

Use this checklist to complete the Linked List Queue project. The assignment migrates your queue implementation off arrays and onto a singly linked structure with in-place Reverse and Interleave operations.

### Prerequisites
- Install the .NET 9 SDK and Git (if using the Git workflow).
- Open the repository in a code editor; VS Code + C# extension works well.
- Skim `Project_Instructions.md` once before coding so the bigger picture is clear.

## Workflows

### Option A: Clone with Git and work locally
1. Clone and open the repo:
   ```bash
   git clone <your-repo-url>
   cd <your-repo-folder>
   ```
2. Read every section of `Project_Instructions.md`, focusing on:
   - How the private nested `Node` stores data + next pointers
   - Queue invariants (`front`, `rear`, `count`) for empty vs non-empty states
   - Detailed guidance for Reverse (pointer flipping) and Interleave (split + merge)
3. Create `proj-3/LinkedListQueue.cs` if it does not exist.
4. Implement Problems 1–14 sequentially inside that file. Keep fields private and update `front`, `rear`, and `count` consistently.
5. After each major milestone, run the automated tests:
   ```bash
   dotnet run --project proj-3
   ```
   Address any failing `Debug.Assert` before moving on.
6. When all sections print ✓ and the suite ends with `=== All Tests Passed! ===`, commit and push:
   ```bash
   git add proj-3/LinkedListQueue.cs
   git commit -m "Complete Project 3: Linked List Queue"
   git push origin main
   ```

### Option B: Download ZIP, work locally, then paste into GitHub
1. Download and extract the repository ZIP.
2. Open the folder in your editor and read `Project_Instructions.md` carefully.
3. Work directly within `proj-3/`:
   ```bash
   cd proj-3
   dotnet run
   # Edit LinkedListQueue.cs and re-run tests until they all pass
   ```
4. Upload `proj-3/LinkedListQueue.cs` via GitHub's web editor once satisfied ("Add file" → "Create new file" → paste code → commit).

## Running and building
- Inside `proj-3/`: `dotnet run`
- From repo root: `dotnet run --project proj-3`
- Optional: `dotnet build --project proj-3` for a quicker compile check.

## What to create
- `proj-3/LinkedListQueue.cs` containing the full queue implementation with nested `Node` and all required methods.
- No other new files are necessary; `Program.cs` and `proj-3.csproj` are already configured.

## What to submit
- Push a working `LinkedListQueue.cs` to your repository.
- Ensure `dotnet run --project proj-3` completes without assertion failures.
- Verify on GitHub that `proj-3/LinkedListQueue.cs` is present.

## Problem Implementation Order
Follow the order below; later features rely on earlier fundamentals:
1. Problems 1–3: Define the private `Node` class, queue fields, and constructor.
2. Problem 4: `GetCount()` + `IsEmpty()` accessors.
3. Problems 5–7: Core queue operations (`Enqueue`, `Dequeue`, `Peek`). Throw `InvalidOperationException` with the exact messages from the instructions when empty.
4. Problems 8–10: Non-mutating helpers (`Display`, `Contains`) and `Clear()`.
5. Problems 11–12: Capacity parity methods (`GetCapacity` returning `int.MaxValue`, `IsFull` returning false).
6. Problem 13: `Reverse()` — iterate once, flipping pointers while keeping track of `prev`, `current`, `next`; swap `front`/`rear` at the end.
7. Problem 14: `Interleave()` — find the midpoint (`(count+1)/2` split), detach the back half, then weave nodes front/back until one list empties.

## Common Pitfalls to Avoid
- Forgetting to update both `front` and `rear` when the queue transitions between empty/non-empty states.
- Dropping reference to the remainder of the list when reversing—always store `next` before rewiring.
- Leaving `rear.Next` pointing at old nodes after `Interleave()`; be sure the final node terminates with `null`.
- Returning incorrect strings from `Display()` (pay attention to brackets and comma spacing).
- Allowing `count` to drift from the actual node total—increment/decrement exactly once per enqueue/dequeue/clear.
- Throwing the wrong exception type or message for empty `Dequeue()`/`Peek()` calls.

Work methodically, test often, and refer back to `Project_Instructions.md` whenever behavior is unclear.
