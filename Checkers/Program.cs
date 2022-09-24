using System;
using System.Collections.Generic;
using System.Threading;
using CellPos = System.Tuple<int, int>; // position on the board

namespace Checkers {
    class Program {

        // Will be removed soon
        public static void Main(String[] args) {
            Random rand = new Random();
            
            Console.WriteLine("Welcome to CHECKERS!!!");
            Console.Write("Select mode: \n> 1: 1 player game\n> 2: 2 player game\nEnter a digit: ");
            string? mode = Console.ReadLine();
            bool _2playerGame = mode == "2";

            Player player = Player.White;

            if (!_2playerGame) {
                Console.Write("Select your color (w/b): ");
                string? color = Console.ReadLine();

                if (color == "b") player = Player.Black;
                else if (color == "w") player = Player.White;
                else player = (Player)rand.Next(1, 3);
            }

            CheckersAI computer = new CheckersAI(4, 50, 5, 2F);

            Console.WriteLine("--------");
            Console.WriteLine("Game started");
            if (!_2playerGame)
                Console.WriteLine("You play as {0}", player);
            Thread.Sleep(2000);

            // If false, then the player is currently choosing a piece to move.
            // Otherwise they are choosing a move for that piece.
            bool pieceSelected = false;
            CellPos selectedPos = new CellPos(-1, -1);
            int stepNumber = 0;
            List<Move> selectedPieceMoves = new List<Move>();
            Game game = new Game(new Checkerboard(10, 4)); // International checkers 
            while (game.GameState == GameState.InProcess) {
                // Player's turn
                if (game.PlayerToMove == player || _2playerGame) {
                    Console.Clear();
                    Console.WriteLine("{0} to move", game.PlayerToMove);
                    if (!pieceSelected) {
                        DisplayBoard(game.Board, game.PlayerToMove,
                            new CellPos(-1, -1), new List<Move>(), 0,
                            game.LastMovePoints);
                        
                        game.DetermineGameState();
                        if (game.GameState != GameState.InProcess) break;

                        // Select a cell with a piece.
                        // The user should type a letter and a number, like in chess.
                        // Example: a1, e4, c5.
                        Console.WriteLine("Select your piece.");
                        Console.Write("Type a cell's notation (letter-number): ");
                        String? cellNotation = Console.ReadLine();
                        CellPos cellPos = FromNotation(cellNotation);

                        // If we got incorrect coordinates, ask the player to try again
                        while (cellPos.Item1 == -1 || cellPos.Item2 == -1 ||
                               !GameMechanics.Correct(game.Board, cellPos.Item1, cellPos.Item2) ||
                               GameMechanics.Side(game.Board[cellPos.Item1, cellPos.Item2]) != game.PlayerToMove) {
                            Console.WriteLine("Invalid, please try again!");
                            Console.Write("Type a cell's notation (letter-number): ");
                            cellNotation = Console.ReadLine();
                            cellPos = FromNotation(cellNotation);
                        }

                        selectedPos = cellPos;
                        pieceSelected = true;
                        Console.WriteLine("You've selected the piece at {0}", cellNotation);
                        Thread.Sleep(500);
                    }
                    else {
                        Console.Clear();
                        Console.WriteLine("{0} to move", game.PlayerToMove);
                        // A move is displayed on the board as a number or a letter.

                        if (stepNumber == 0) {
                            // Add only the moves for the selected piece to selectedPieceMoves.
                            foreach (Move move in game.GetAllMoves()) {
                                if (move[0].StartX == selectedPos.Item1 &&
                                    move[0].StartY == selectedPos.Item2)
                                    selectedPieceMoves.Add(move);
                            }

                            if (selectedPieceMoves.Count == 0) {
                                DisplayBoard(game.Board, game.PlayerToMove,
                                    selectedPos, new List<Move>(), 0, game.LastMovePoints);
                                Console.WriteLine("This piece has no moves!");
                                Console.WriteLine("Choose another piece");
                                Thread.Sleep(1000);
                                pieceSelected = false;
                                continue;
                            }
                        }

                        DisplayBoard(game.Board, game.PlayerToMove,
                            selectedPos, selectedPieceMoves, stepNumber, game.LastMovePoints);

                        game.DetermineGameState();
                        if (game.GameState != GameState.InProcess) break;

                        Console.WriteLine(stepNumber == 0
                            ? "Select your move or type \"cancel\" to cancel."
                            : "Select your move.");

                        int moveNumber = -1;
                        while (moveNumber < 0 || moveNumber >= selectedPieceMoves.Count) {
                            Console.Write("Enter one of the numbers and letters shown on the board: ");
                            string? moveDigit = Console.ReadLine();
                            while (string.IsNullOrEmpty(moveDigit) || moveDigit.Length != 1) {

                                if (moveDigit == "cancel" && stepNumber == 0) {
                                    pieceSelected = false;
                                    selectedPieceMoves.Clear();
                                    break;
                                }

                                Console.WriteLine("Incorrect, please try again!");
                                Console.Write("Enter one of the numbers and letters shown on the board: ");
                                moveDigit = Console.ReadLine();
                            }

                            if (!pieceSelected)
                                break;

                            if (moveDigit[0] >= '0' && moveDigit[0] <= '9') moveNumber = moveDigit[0] - '0';
                            else moveNumber = moveDigit[0] - 'A' + 10;
                            if (moveNumber < 0 || moveNumber >= selectedPieceMoves.Count)
                                Console.WriteLine("Incorrect, please try again!");
                        }

                        if (!pieceSelected)
                            continue;

                        if (stepNumber == 0)
                            game.ClearMovePoints();

                        Move selectedMove = selectedPieceMoves[moveNumber];
                        game.ExecuteStep(selectedMove[stepNumber]);
                        // Remove all moves that don't contain
                        // the step we just executed
                        int moveCounter = 0;
                        while (moveCounter < selectedPieceMoves.Count) {
                            if (selectedPieceMoves[moveCounter][stepNumber].FinishX !=
                                selectedMove[stepNumber].FinishX ||
                                selectedPieceMoves[moveCounter][stepNumber].FinishY !=
                                selectedMove[stepNumber].FinishY)
                                selectedPieceMoves.RemoveAt(moveCounter);
                            else moveCounter++;
                        }

                        // If the move is a king move, increment DrawMoves
                        if (selectedMove.StepCount == 1 &&
                            selectedMove[0].CaptureX == -1 &&
                            selectedMove[0].CaptureY == -1 &&
                            GameMechanics.IsKing(game.Board[selectedMove[0].FinishX,
                                selectedMove[0].FinishY]))
                            game.Board.DrawMoves++;
                        else game.Board.DrawMoves = 0;

                        stepNumber++;
                        if (stepNumber == selectedMove.StepCount) {
                            // game.ClearMovePoints();
                            game.NextMove();
                            pieceSelected = false;
                            stepNumber = 0;
                            selectedPieceMoves.Clear();
                            selectedPos = new CellPos(-1, -1);
                        }
                    }
                }
                // Computer's turn
                else {
                    Console.Clear();
                    Console.WriteLine("{0} to move", game.PlayerToMove);
                    DisplayBoard(game.Board, player, new CellPos(-1, -1), new List<Move>(),
                        0, game.LastMovePoints);
                    
                    game.DetermineGameState();
                    if (game.GameState != GameState.InProcess) break;
                    
                    Console.WriteLine("Computer is thinking...");
                    // Thread.Sleep(1000);

                    game.ClearMovePoints();
                    Move move = computer.ChooseBestMove(game.Board);
                    game.ExecuteMove(move);
                }
            }

            DisplayBoard(game.Board, player, new CellPos(-1, -1),
                new List<Move>(), 0, game.LastMovePoints);
            
            switch (game.GameState) {
                case GameState.Draw:
                    Console.WriteLine("The game is a draw!");
                    break;
                case GameState.WhiteWon:
                    Console.WriteLine("White WON!!!");
                    break;
                case GameState.BlackWon:
                    Console.WriteLine("Black WON!!!");
                    break;
            }
            
            Console.WriteLine("Thank you for the game!\n--------");
        }

        // Displays the board in the console.
        private static void DisplayBoard(Checkerboard board, Player playerSView,
            CellPos selected, List<Move> moves, int stepNumber, List<CellPos> lastMovePoints) {
            // This strange "for" statement displays board
            // from White's view or from the Black's view,
            // depending on which player is to move.
            for (int y = playerSView == Player.Black ? 0 : board.Size - 1;
                 playerSView == Player.Black ? y < board.Size : y >= 0; 
                 y += playerSView == Player.Black ? 1 : -1) {
                
                Console.ResetColor();
                Console.Write("{0} ", (y + 1).ToString().PadLeft(2, ' '));
                for (int x = playerSView == Player.White ? 0 : board.Size - 1;
                     playerSView == Player.White ? x < board.Size : x >= 0;
                     x += playerSView == Player.White ? 1 : -1) {
                    
                    Console.BackgroundColor = (x + y) % 2 == 0 ? ConsoleColor.Gray : ConsoleColor.White;

                    ConsoleColor whiteColor;
                    if (selected.Item1 == x && selected.Item2 == y)
                        whiteColor = ConsoleColor.Yellow;
                    else whiteColor = ConsoleColor.White;
                    ConsoleColor blackColor;
                    if (selected.Item1 == x && selected.Item2 == y)
                        blackColor = ConsoleColor.Blue;
                    else blackColor = ConsoleColor.Red;
                    
                    switch (board[x, y]) {
                        case Square.Empty:
                            // If (x + y) % 2 == 0, then
                            // there may be a number or a letter
                            // meaning that a piece can move there
                            // (see code below).
                            if ((x + y) % 2 != 0)
                                Console.Write("   ");
                            break;
                        case Square.WhiteMan:
                            Console.ForegroundColor = whiteColor;
                            Console.Write(" ⛂ ");
                            break;
                        case Square.WhiteKing:
                            Console.ForegroundColor = whiteColor;
                            Console.Write(" ⛃ ");
                            break;
                        case Square.BlackMan:
                            Console.ForegroundColor = blackColor;
                            Console.Write(" ⛂ ");
                            break;
                        case Square.BlackKing:
                            Console.ForegroundColor = blackColor;
                            Console.Write(" ⛃ ");
                            break;
                        case Square.WhiteCaptured:
                        case Square.BlackCaptured:
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write(" ⛀ ");
                            break;
                    }

                    if ((x + y) % 2 == 0 && board[x, y] == Square.Empty) {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(" ");
                        // Display a number meaning a move
                        bool moveFound = false;
                        for (int i = 0; i < moves.Count; i++) {
                            if (x == moves[i][stepNumber].FinishX &&
                                y == moves[i][stepNumber].FinishY) {
                                if (i < 10) Console.Write(i);
                                else Console.Write((char)('A' + i));
                                moveFound = true;
                                break;
                            }
                        }

                        if (!moveFound) {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            // Display a dot if there is a "last move point"
                            foreach (CellPos pos in lastMovePoints) {
                                if (pos.Item1 == x && pos.Item2 == y) {
                                    moveFound = true;
                                    Console.Write("•");
                                }
                            }
                        }

                        if (!moveFound) Console.Write(" ");
                        Console.Write(" ");
                    }
                }

                Console.ResetColor();
                Console.WriteLine();
            }
            Console.ResetColor();
            Console.WriteLine(playerSView == Player.White
                ? "    a  b  c  d  e  f  g  h  i  j"
                : "    j  i  h  g  f  e  d  c  b  a");
        }

        // Function that converts letter-digit notation (similar to chess notation)
        // into position on the board.
        private static CellPos FromNotation(String? notation) {
            if (string.IsNullOrEmpty(notation) ||
                notation[0] < 'a' || notation[0] > 'j' ||
                notation.Length > 3) return new CellPos(-1, -1);
            try {
                return new CellPos(notation[0] - 'a', Convert.ToInt32(notation.Substring(1)) - 1);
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