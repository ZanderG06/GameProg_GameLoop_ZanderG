using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProg_GameLoop_ZanderG
{
    internal class Program
    {
        static char[,] map =
        {
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '},
            { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '}
        };
        
        static bool isPlaying = true;
        static int horizontalInput = 0;
        static int verticalInput = 0;
        static int horizontalPos = 0;
        static int verticalPos = 0;
        static int tickMs = 17;
        static float sharkHPos = 19f;
        static float sharkVPos = 19f;
        
        static void Main(string[] args)
        {
            Console.CursorVisible = false;

            while (isPlaying)
            {
                ProcessInput();
                Update();
                Draw();

                Thread.Sleep(tickMs);
            }
        }

        static void ProcessInput()
        {
            horizontalInput = 0;
            verticalInput = 0;

            if (!Console.KeyAvailable)
            {
                return;
            }

            ConsoleKeyInfo keyInput = Console.ReadKey(true);

            if (keyInput.Key == ConsoleKey.A) horizontalInput--;

            if (keyInput.Key == ConsoleKey.D) horizontalInput++;

            if (keyInput.Key == ConsoleKey.W) verticalInput--;

            if (keyInput.Key == ConsoleKey.S) verticalInput++;

            if (keyInput.Key == ConsoleKey.Q) isPlaying = false;
        }

        static void Update()
        {
            verticalPos += verticalInput;
            horizontalPos += horizontalInput;

            if (verticalPos <= 0) verticalPos = 0;
            if (horizontalPos <= 0) horizontalPos = 0;
            if (verticalPos >= 19) verticalPos = 19;
            if (horizontalPos >= 19) horizontalPos = 19;

            if ((int)sharkVPos < verticalPos) sharkVPos += .1f;
            if ((int)sharkVPos > verticalPos) sharkVPos -= .1f;
            if ((int)sharkHPos < horizontalPos) sharkHPos += .1f;
            if ((int)sharkHPos > horizontalPos) sharkHPos -= .1f;

            if (verticalPos == (int)sharkVPos && horizontalPos == (int)sharkHPos) isPlaying = false;
        }

        static void Draw()
        {
            //Console.Clear();
            Console.SetCursorPosition(0, 0);

            Console.BackgroundColor = ConsoleColor.Blue;
            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++) Console.Write(map[j, i]);
                Console.Write("\n");
            }
            Console.BackgroundColor = ConsoleColor.Black;

            Console.SetCursorPosition(horizontalPos, verticalPos);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("O");

            Console.SetCursorPosition((int)sharkHPos, (int)sharkVPos);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("^");
        }
    }
}
