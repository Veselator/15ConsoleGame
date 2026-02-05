namespace Fifteen
{
    internal class Program
    {
        private static bool isRunning = true;
        private static Grid _mainGrid;
        private static InputHandler _inputHandler;

        public static void Main(string[] args)
        {
            SetupConsole();
            PrintTitle();

            DifficultyLevel difficulty = GetDifficulty();
            if (!isRunning) return;
            Console.Clear();

            _mainGrid = new Grid(GetGridSize(difficulty));
            _inputHandler = new InputHandler(_mainGrid);

            GridRandomizer.RandomizeGrid(_mainGrid, GetRandomWalk(difficulty));

            int playerInputYPos = 0;

            do
            {
                if (_mainGrid.IsWin())
                {
                    Console.WriteLine("\n\n   \u001b[38;2;255;255;0m" +
                        "You won! Press Enter to exit..." +
                        "\u001b[0m");
                    Console.ReadLine();
                    isRunning = false;
                    break;
                }

                Console.SetCursorPosition(0, 1);

                GridPrinter.PrintGrid(_mainGrid);
                Console.Write($"   Turn N{_inputHandler.NumOfSteps}!\n" +
                    "   Select option:\n" +
                    "   Top/t/w, left/l/a, right/r/d, bottom/b/s - directions to go\n" +
                    "   back/undo - undo last action\n" +
                    "   > ");

                if (playerInputYPos == 0) playerInputYPos = Console.CursorTop;

                Console.Write("                        ");
                Console.SetCursorPosition(5, playerInputYPos);

                _inputHandler.Handle(GetActionFromString(Console.ReadLine().ToLower()));
            }
            while (isRunning);

            Console.ReadLine();
        }

        static private int GetGridSize(DifficultyLevel dl)
        {
            switch (dl)
            {
                default:
                case DifficultyLevel.Easy:
                    return 4;
                case DifficultyLevel.Middle:
                    return 5;
                case DifficultyLevel.Hard:
                    return 8;
            }
        }

        static private int GetRandomWalk(DifficultyLevel dl)
        {
            switch (dl)
            {
                default:
                case DifficultyLevel.Easy:
                    return 15;
                case DifficultyLevel.Middle:
                    return 85;
                case DifficultyLevel.Hard:
                    return 100;
            }
        }

        static private DifficultyLevel GetDifficulty()
        {
            ConsoleKeyInfo keyInfo;
            do
            {
                Console.Write("\n   Pick up difficulty (0 - 2):\n" +
                    "      1 - easy;\n" +
                    "      2 - middle;\n" +
                    "      3 - hard;\n" +
                    "      e - exit;\n\n" +
                    "   > ");

                keyInfo = Console.ReadKey();

                if (keyInfo.Key == ConsoleKey.D1) return DifficultyLevel.Easy;
                if (keyInfo.Key == ConsoleKey.D2) return DifficultyLevel.Middle;
                if (keyInfo.Key == ConsoleKey.D3) return DifficultyLevel.Hard;
                if (keyInfo.Key == ConsoleKey.E)
                {
                    isRunning = false;
                    return 0;
                }
            }
            while (true);
        }

        static private InputActionType GetActionFromString(string inputString)
        {
            switch (inputString)
            {
                case "t":
                case "w":
                case "top":
                    return InputActionType.Top;
                case "r":
                case "d":
                case "right":
                    return InputActionType.Right;
                case "b":
                case "s":
                case "bottom":
                    return InputActionType.Bottom;
                case "a":
                case "l":
                case "left":
                    return InputActionType.Left;

                case "back":
                case "undo":
                    return InputActionType.Undo;

                default:
                    return InputActionType.None;
            }
        }

        static private void SetupConsole()
        {
            Console.OutputEncoding = System.Text.Encoding.Unicode;
            Console.Title = "15 game by Borys Solomka";
        }

        static private void PrintTitle()
        {
            Console.WriteLine();
            Console.Write("\u001b[38;2;0;255;0m");
            Console.WriteLine("    ****   *******                ");
            Console.WriteLine("       *   *                      ");
            Console.WriteLine("       *   *                      ");
            Console.WriteLine("       *   *******     By Borys   ");
            Console.WriteLine("       *         *      Solomka   ");
            Console.WriteLine("       *         *                ");
            Console.WriteLine("      ***  ******* - game         ");
            Console.Write("\u001b[0m");
        }
    }
}
