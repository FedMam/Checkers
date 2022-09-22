using System;
using System.Collections.Generic;
using CellPos = System.Tuple<int, int>; // position on the board

namespace Checkers {
    class Program {

        // Will be removed soon
        public static void Main(String[] args) {
            Checkerboard board = new Checkerboard(10, 4);

            Random rand = new Random();
            for (int x = 0; x < board.Size; x++) {
                for (int y = 0; y < board.Size; y++) {
                    if ((x + y) % 2 == 0)
                        if (rand.Next(0, 5) == 0)
                            board[x, y] = (Square)rand.Next(-2, 3);
                        else board[x, y] = Square.Empty;
                    else board[x, y] = Square.Empty;
                }
            }

            board.PlayerToMove = Player.Black;

            DisplayBoard(board);

            Move[] moves = GameMechanics.GetAllMoves(board);
            foreach (Move move in moves) {
                Console.WriteLine("Move:");
                for (int i = 0; i < move.StepCount; i++) {
                    Console.WriteLine(move[i]);
                }
            }
        }

        // Displays the board in the console.
        public static void DisplayBoard(Checkerboard board) {
            Console.Clear();
            for (int y = board.Size - 1; y >= 0; y--) {
                Console.ResetColor();
                Console.Write(y);
                for (int x = 0; x < board.Size; x++) {
                    if ((x + y) % 2 == 0)
                        Console.BackgroundColor = ConsoleColor.Gray;
                    else Console.BackgroundColor = ConsoleColor.White;
                    switch (board[x, y]) {
                        case Square.Empty:
                            Console.Write("   ");
                            break;
                        case Square.WhiteMan:
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write(" O ");
                            break;
                        case Square.WhiteKing:
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("(O)");
                            break;
                        case Square.BlackMan:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write(" @ ");
                            break;
                        case Square.BlackKing:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write("(@)");
                            break;
                        case Square.WhiteCaptured:
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.Write(" x ");
                            break;
                        case Square.BlackCaptured:
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.Write(" x ");
                            break;
                    }
                }
                Console.ResetColor();
                Console.WriteLine();
            }
            Console.ResetColor();
            Console.WriteLine("  a  b  c  d  e  f  g  h  i  j");
        }

        // Function that converts letter-digit notation (similar to chess notation)
        // into position on the board.
        public static CellPos FromNotation(String notation) {
            if (notation.Length == 0 ||
                notation[0] < 'a' || notation[0] > 'j' ||
                notation.Length > 3) return new CellPos(-1, -1);
            try {
                return new CellPos(notation[0] - 'a', Convert.ToInt32(notation.Substring(1)));
            }
            catch (Exception) {
                return new CellPos(-1, -1);
            }
        }
        
        // Function that converts position on the board 
        // into letter-digit notation (similar to chess notation).
        public static String ToNotation(CellPos position) => (position.Item1 + 'a').ToString()
                                                             + position.Item2;

        //

        /*
         
        // Initialization code. Don't use any Avalonia, third-party APIs or any
        // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
        // yet and stuff might break.
        [STAThread]
        public static void Main(string[] args) => BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);

        // Avalonia configuration, don't remove; also used by visual designer.
        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .LogToTrace();
                
        */
    }
}