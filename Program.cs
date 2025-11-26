using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace CRAZYMAZE
{
    internal class Program
    {
        private static Dictionary<string, char> maze = new Dictionary<string, char>();
        private static int width = 0;
        private static int height = 0;

        private static (int x, int y) player;
        private static List<(int x, int y)> monsters = new List<(int x, int y)>();        // BFS Monsters
        private static List<(int x, int y)> dfsMonsters = new List<(int x, int y)>();    // DFS Monsters
        private static (int x, int y)? exitPos = null;

        private static string scoreFile = "scores.txt";

        private static string Key(int x, int y) => x + "," + y;
        private static bool Passable(int x, int y)
        {
            var k = Key(x, y);
            return maze.ContainsKey(k) && maze[k] != '#';
        }

        static void Main(string[] args)
        {
            Console.CursorVisible = false;

            // Ask user if they want to delete scores at start
            Console.WriteLine("Do you want to delete all high-score records? (Y/N)");
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Y)
                DeleteScores();

            var path = "maze.txt";
            if (!File.Exists(path))
            {
                File.WriteAllText(path,
@"####################
#P       #         #
#  ####  #  ####   #
#     #     #  #   #
#  #  #######  #   #
#  #            #  #
#  ####  ###### #  #
#      M    D    E #
####################");

                Console.WriteLine("No maze.txt found — a sample maze has been created.");
                Console.WriteLine("Press any key to start.");
                Console.ReadKey(true);
            }

            LoadMaze(path);

            if (exitPos == null)
            {
                Console.WriteLine("Error: Exit 'E' not found in maze.txt");
                return;
            }

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            while (true)
            {
                Render();

                var keyInfo = Console.ReadKey(true);
                HandlePlayerInput(keyInfo.Key);

                // Win check
                if (exitPos.HasValue && player.x == exitPos.Value.x && player.y == exitPos.Value.y)
                {
                    Render();
                    stopwatch.Stop();
                    double finalTime = stopwatch.Elapsed.TotalSeconds;

                    Console.SetCursorPosition(0, height + 2);
                    Console.WriteLine($"You reached the exit. You win! Time: {finalTime:N2}s");

                    SaveScore(finalTime);
                    ShowHighScores();

                    break;
                }

                // Lose to any monster
                if (monsters.Contains(player) || dfsMonsters.Contains(player))
                {
                    Render();
                    Console.SetCursorPosition(0, height + 2);
                    Console.WriteLine("A monster caught you. You lose.");
                    ShowHighScores();
                    break;
                }

                MoveMonsters();
                MoveDFSMonsters();

                // Lose after monsters move
                if (monsters.Contains(player) || dfsMonsters.Contains(player))
                {
                    Render();
                    Console.SetCursorPosition(0, height + 2);
                    Console.WriteLine("A monster caught you. You lose.");
                    ShowHighScores();
                    break;
                }
            }

            Console.SetCursorPosition(0, height + 4);
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey(true);
        }

        private static void LoadMaze(string path)
        {
            maze.Clear();
            monsters.Clear();
            dfsMonsters.Clear();
            exitPos = null;

            var lines = File.ReadAllLines(path);
            height = lines.Length;
            width = lines.Max(l => l.Length);

            for (int y = 0; y < height; y++)
            {
                var line = lines[y];
                for (int x = 0; x < width; x++)
                {
                    char c = x < line.Length ? line[x] : ' ';
                    var k = Key(x, y);
                    maze[k] = c;

                    if (c == 'P')
                        player = (x, y);
                    else if (c == 'M')
                        monsters.Add((x, y));
                    else if (c == 'D')
                        dfsMonsters.Add((x, y));
                    else if (c == 'E')
                        exitPos = (x, y);
                }
            }
        }

        private static void Render()
        {
            Console.SetCursorPosition(0, 0);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    var pos = (x, y);
                    if (player == pos)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write('P');
                    }
                    else if (monsters.Contains(pos))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write('M');
                    }
                    else if (dfsMonsters.Contains(pos))
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write('D');
                    }
                    else
                    {
                        var k = Key(x, y);
                        char ch = maze.ContainsKey(k) ? maze[k] : ' ';
                        if (ch == 'P' || ch == 'M' || ch == 'D')
                            ch = ' ';

                        Console.ForegroundColor = ch == 'E' ? ConsoleColor.Yellow : ConsoleColor.Gray;
                        Console.Write(ch);
                    }
                }
                Console.WriteLine();
            }

            Console.ResetColor();
            Console.SetCursorPosition(0, height);
            Console.WriteLine("Use Arrow keys or WASD to move. Reach E to win. Avoid M & D.");
            Console.WriteLine("Press Delete key to clear all high scores.");
        }

        private static void HandlePlayerInput(ConsoleKey key)
        {
            int dx = 0, dy = 0;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                case ConsoleKey.W: dy = -1; break;

                case ConsoleKey.DownArrow:
                case ConsoleKey.S: dy = 1; break;

                case ConsoleKey.LeftArrow:
                case ConsoleKey.A: dx = -1; break;

                case ConsoleKey.RightArrow:
                case ConsoleKey.D: dx = 1; break;

                case ConsoleKey.Delete: // Press Delete key to remove scores
                    DeleteScores();
                    return;

                default: return;
            }

            int nx = player.x + dx;
            int ny = player.y + dy;

            if (Passable(nx, ny))
                player = (nx, ny);
        }

        private static void MoveMonsters()
        {
            var newPositions = new List<(int, int)>();

            foreach (var mon in monsters)
            {
                var next = NextStepToward(mon, player);
                newPositions.Add(next ?? mon);
            }

            monsters = newPositions;
            Thread.Sleep(60);
        }

        private static void MoveDFSMonsters()
        {
            var newPositions = new List<(int, int)>();

            foreach (var mon in dfsMonsters)
            {
                var next = DFSNextStep(mon, player);
                newPositions.Add(next ?? mon);
            }

            dfsMonsters = newPositions;
        }

        private static (int x, int y)? NextStepToward((int x, int y) start, (int x, int y) target)
        {
            var startKey = Key(start.x, start.y);
            var targetKey = Key(target.x, target.y);

            var q = new Queue<string>();
            var visited = new HashSet<string>();
            var parent = new Dictionary<string, string>();

            q.Enqueue(startKey);
            visited.Add(startKey);

            while (q.Count > 0)
            {
                var cur = q.Dequeue();
                if (cur == targetKey) break;

                var parts = cur.Split(',');
                int cx = int.Parse(parts[0]);
                int cy = int.Parse(parts[1]);

                foreach (var n in Neighbors(cx, cy))
                {
                    var nk = Key(n.x, n.y);
                    if (!visited.Contains(nk) && Passable(n.x, n.y))
                    {
                        visited.Add(nk);
                        parent[nk] = cur;
                        q.Enqueue(nk);
                    }
                }
            }

            if (!visited.Contains(targetKey)) return null;

            var step = targetKey;
            var path = new List<string> { step };

            while (parent.ContainsKey(step))
            {
                step = parent[step];
                path.Add(step);
            }

            path.Reverse();
            if (path.Count >= 2)
            {
                var p = path[1].Split(',');
                return (int.Parse(p[0]), int.Parse(p[1]));
            }

            return null;
        }

        private static (int x, int y)? DFSNextStep((int x, int y) start, (int x, int y) target)
        {
            var stack = new Stack<string>();
            var visited = new HashSet<string>();
            var parent = new Dictionary<string, string>();

            var startKey = Key(start.x, start.y);
            var targetKey = Key(target.x, target.y);

            stack.Push(startKey);
            visited.Add(startKey);

            while (stack.Count > 0)
            {
                var cur = stack.Pop();
                if (cur == targetKey) break;

                var parts = cur.Split(',');
                int cx = int.Parse(parts[0]);
                int cy = int.Parse(parts[1]);

                foreach (var n in Neighbors(cx, cy))
                {
                    var nk = Key(n.x, n.y);
                    if (!visited.Contains(nk) && Passable(n.x, n.y))
                    {
                        visited.Add(nk);
                        parent[nk] = cur;
                        stack.Push(nk);
                    }
                }
            }

            if (!visited.Contains(targetKey)) return null;

            var step = targetKey;
            var path = new List<string> { step };

            while (parent.ContainsKey(step))
            {
                step = parent[step];
                path.Add(step);
            }

            path.Reverse();
            if (path.Count >= 2)
            {
                var p = path[1].Split(',');
                return (int.Parse(p[0]), int.Parse(p[1]));
            }

            return null;
        }

        private static IEnumerable<(int x, int y)> Neighbors(int x, int y)
        {
            yield return (x, y - 1);
            yield return (x, y + 1);
            yield return (x - 1, y);
            yield return (x + 1, y);
        }

        private static void SaveScore(double time)
        {
            List<double> scores = new List<double>();

            if (File.Exists(scoreFile))
            {
                foreach (var line in File.ReadAllLines(scoreFile))
                {
                    if (double.TryParse(line, out double t))
                        scores.Add(t);
                }
            }

            scores.Add(time);
            scores.Sort();

            File.WriteAllLines(scoreFile, scores.Select(s => s.ToString("F2")));
        }

        private static void ShowHighScores()
        {
            Console.WriteLine();
            Console.WriteLine("==== HIGH SCORES ====");

            if (!File.Exists(scoreFile))
            {
                Console.WriteLine("No scores recorded yet.");
                return;
            }

            var lines = File.ReadAllLines(scoreFile);
            if (lines.Length == 0)
            {
                Console.WriteLine("No scores recorded yet.");
                return;
            }

            int rank = 1;
            foreach (var line in lines)
            {
                Console.WriteLine($"{rank}. {line} seconds");
                rank++;
            }
        }

        private static void DeleteScores()
        {
            if (File.Exists(scoreFile))
            {
                File.Delete(scoreFile);
                Console.WriteLine("All high-score records have been deleted.");
            }
            else
            {
                Console.WriteLine("No high-score records found to delete.");
            }
        }
    }
}
