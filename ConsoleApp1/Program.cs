using System;
using System.Threading;

class NeonDash
{
    static void Main()
    {
        Console.CursorVisible = false;
        int width = 20;
        int playerPos = 10;
        int score = 0;
        Random rnd = new Random();
        int obstaclePos = rnd.Next(1, width - 1);
        int obstacleY = 0;

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("--- NEON_DASH_v1.0 ---");
        Console.ResetColor();

        while (true)
        {
            Console.Clear();

            // Draw Obstacle
            if (obstacleY >= 10)
            {
                obstacleY = 0;
                obstaclePos = rnd.Next(0, width);
                score++;
            }

            for (int i = 0; i < 11; i++)
            {
                if (i == obstacleY)
                {
                    Console.WriteLine(new string(' ', obstaclePos) + "#");
                }
                else if (i == 10)
                {
                    Console.WriteLine(new string(' ', playerPos) + "^");
                }
                else { Console.WriteLine(); }
            }

            // Input Logic
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.LeftArrow && playerPos > 0) playerPos--;
                if (key == ConsoleKey.RightArrow && playerPos < width - 1) playerPos++;
            }

            // Collision Check
            if (obstacleY == 10 && playerPos == obstaclePos)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n [SYSTEM_CRASH] Score: {score}");
                break;
            }

            obstacleY++;
            Thread.Sleep(Math.Max(20, 100 - (score * 2))); // Gets faster as you go
        }
    }
}