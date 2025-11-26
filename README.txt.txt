===============================
     LABYRINTH ESCAPE GAME
===============================

Student Name: 
Johnsen Leigh Sarroza
Jensen Kent Sarroza
Zyden Labargan

Section: BSIT-2
Date Created: NOV. 26, 2025

===============================
1. HOW TO RUN THE GAME
===============================
1. Open the project folder in Visual Studio or VS Code.
2. Build the project (Ctrl + Shift + B in VS).
3. Run the program (F5).
4. If "maze.txt" does not exist, the program will automatically generate
   a sample maze file and instruct you to press any key.
5. At the start, you will be asked if you want to delete all high-score records (Y/N).
6. Use the controls below to move the player:

      W / ↑ = Move Up
      S / ↓ = Move Down
      A / ← = Move Left
      D / → = Move Right

Goal:
- Reach the exit 'E' to win.
- Avoid the monsters:
      'M' → BFS pathfinding (shortest path)
      'D' → DFS pathfinding (unpredictable paths)

===============================
2. GAME OVERVIEW
===============================
This is a maze navigation game where the player starts at position 'P'
and must reach the exit 'E' while avoiding monsters 'M' and 'D'.

The maze is stored in "maze.txt" and loaded at runtime. Walls are marked
with '#', and open paths are spaces.

The BFS monster actively chases the player along the shortest path,
while the DFS monster moves unpredictably and may get stuck in dead ends.

A high-score table is saved in "scores.txt", storing completion times.

Players can delete all high-score records by pressing the **Delete key** 
at any time or choosing to delete at the start of the game.

===============================
3. DATA STRUCTURES USED
===============================
The project uses FOUR (4) major data structures required by the syllabus.

---------------------------------------------------
A. Dictionary (Map)
---------------------------------------------------
Used to store the maze grid:
    Dictionary<string, char> maze;

The dictionary maps a coordinate key "x,y" to a character representing
a tile in the maze ('#', ' ', 'P', 'E', etc.).
This allows O(1) lookup whether a cell is a wall, floor, exit, etc.

Reason:
- Fast lookup and update
- Flexible for dynamic entity movement

---------------------------------------------------
B. List
---------------------------------------------------
Used for:
    - Tracking BFS and DFS monster positions
    - Storing path nodes reconstructed during BFS/DFS

Example:
    List<(int x, int y)> monsters;

Reason:
- Easy to add/remove monsters
- Index-based access
- Allows dynamic resizing

---------------------------------------------------
C. Queue
---------------------------------------------------
Used for BFS algorithm when monsters chase the player:

    Queue<string> q;

Reason:
- BFS requires FIFO structure
- Ensures shortest path is explored correctly

---------------------------------------------------
D. HashSet
---------------------------------------------------
Used to track visited tiles during BFS/DFS:

    HashSet<string> visited;

Reason:
- Prevents revisiting nodes
- O(1) membership testing
- Essential for BFS/DFS efficiency

---------------------------------------------------
E. (Implicit) Graph Structure
---------------------------------------------------
The maze is treated as an implicit graph:
- Each passable tile is a node
- Edges exist between adjacent passable tiles

Neighbors are explored using:
    (x, y-1), (x, y+1), (x-1, y), (x+1, y)

This satisfies the requirement of using graph concepts.

===============================
4. WHY THESE DATA STRUCTURES?
===============================
These structures were chosen because:

- BFS requires **Queue**, **HashSet**, and graph adjacency.
- DFS requires **Stack**, **HashSet**, and graph adjacency.
- The maze needs fast access → **Dictionary** is ideal.
- Dynamic movement of entities (monsters) → **List** is ideal.
- Pathfinding naturally fits graph representations.

They ensure:
- Fast performance
- Clean, readable code
- Correct implementation of shortest-path and DFS algorithms

===============================
5. HOW THE MONSTER AI WORKS
===============================
1. BFS Monster ('M') calls NextStepToward() every turn:
    - Performs BFS search from monster → player.
    - Reconstructs the shortest path.
    - Moves one step along this path.
2. DFS Monster ('D') calls DFSNextStep() every turn:
    - Performs DFS search from monster → player.
    - Moves along the path (may get lost in dead ends).

If BFS/DFS cannot find the player:
- Monster does not move.

===============================
6. HIGH-SCORE MANAGEMENT
===============================
- Completion times are recorded in "scores.txt" and automatically sorted.
- High scores are displayed after winning or losing.
- To delete all high scores:
    - Press the **Delete key** during the game
    - OR choose to delete at the start prompt

===============================
7. FILES INCLUDED
===============================
- Program.cs (main game logic)
- maze.txt (loadable maze layout)
- scores.txt (high-score table)
- README.txt (this file)

===============================
8. CREDITS
===============================
Created by: 3Coders
Course: Data Structures & Algorithms  
Instructor: Dion Odessy A. Padua
