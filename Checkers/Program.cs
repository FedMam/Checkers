using System;
using System.Collections.Generic;
using System.Threading;
using CellPos = System.Tuple<int, int>; // position on the board

namespace Checkers {
    class Program {

        // Display parameters
        static ConsoleColor[] colors = new[] {
            ConsoleColor.White, // white cell colour
            ConsoleColor.Gray, // black cell color
            ConsoleColor.White, // white piece color
            ConsoleColor.Red, // black piece color
            ConsoleColor.Yellow, // selected white piece color
            ConsoleColor.Blue, // selected black piece color
            ConsoleColor.Green, // move digit color
            ConsoleColor.Cyan // captured piece & move dot color
        };
        static string[] symbols = new [] {
            " ⛂ ", // white piece
            " ⛂ ", // black piece
            " ⛃ ", // white king
            " ⛃ ", // black king
            " ⛀ ", // captured piece
            "•" // last move dot
        };
        
        public static void Main(String[] args) {
            Random rand = new Random();

            Intro();
            Thread.Sleep(2500);
            
            // This is displayed on screen so that the user can see
            // if it is displayed correctly.
            Checkerboard testBoard = Checkerboard.FromString(4, 
                "+#+#/W+W+/+@+@/O+O+", Player.White);

            int mode = 0;
            while (mode != 1 && mode != 2) {
                Console.Clear();
                DisplayBoard(testBoard, Player.White);
                Console.Write("> 1: 1 player game\n> 2: 2 player game\n" +
                              "> 3: Settings\n> 4: Help\n> 5: About\nEnter a digit: ");
                string? smode = Console.ReadLine();
                try {
                    mode = Convert.ToInt32(smode);
                }
                catch {
                    Console.WriteLine("Incorrect, please try again!");
                    Thread.Sleep(500);
                    continue;
                }

                if (mode == 3) Settings(testBoard);
                if (mode == 4) Help();
                if (mode == 5) About();
            }

            Player player = Player.White;
            
            CheckersAI computer = new CheckersAI(3, 50);
            string AIName = String.Empty;

            if (mode != 2) {
                Console.Write("Select your color (w/b): ");
                string? color = Console.ReadLine();

                if (color == "b") player = Player.Black;
                else if (color == "w") player = Player.White;
                else player = (Player)rand.Next(1, 3);
                
                AIDescription[] AIs = new AIDescription[] {
                    new AIDescription("Jack", "Very Easy", 
                        "Jack is new to checkers, so can you teach him a little?",
                        1, 1400, 2F, 1.3F, false),
                    new AIDescription("Jenny", "Easy", 
                        "Jenny has just started playing, and she just wants to have a bit of fun.",
                        1, 800, 3F, 1, false),
                    new AIDescription("Stewart", "Easy", 
                        "Stewart thinks more pieces of the board = more chances to win!",
                        1, 500, 3F, 0.7F, false),
                    new AIDescription("Bob", "Normal", 
                        "Though Bob isn\'t experienced at all, he\'s always hoping to win!",
                        2, 1000, 5F, 1.1F, false),
                    new AIDescription("Lucy", "Normal", 
                        "Lucy\'s goal of the game is to get lots and lots of kings.",
                        2, 500, 10F, 0.9F, false),
                    new AIDescription("Tony", "Normal", 
                        "Tony is usually calm and peaceful, but not while playing checkers!",
                        2, 300, 5F, 1.3F),
                    new AIDescription("Willy", "Normal", 
                        "Willy strives to be an accurate player and thinks about the benefit of all his moves.",
                        3, 600, 2.3F, 0.8F, false),
                    new AIDescription("Nancy", "Skilled", 
                        "Get your pieces ready to fly off the board during insane combinations!",
                        3, 150, 4.4F, 1.5F),
                    new AIDescription("Roy", "Skilled", 
                        "Beware Roy\'s kings!!!",
                        3, 100, 6F, 1.1F),
                    new AIDescription("Ostin", "Hard", 
                        "And now Ostin is against you, with everything he\'s got!",
                        4, 50, 4.2F, 0.8F),
                    new AIDescription("Linda", "Hard", 
                        "Linda will knock all your pieces off the board faster than you notice it!",
                        4, 10),
                    new AIDescription("Craig", "Master", 
                        "WARNING! Craig will put pressure on your processor and " +
                        "can waste hundreds of MBs of your RAM. Hovewer that\'s worth defeating you!",
                        5, 0.5F)
                };

                Console.Clear();
                Console.WriteLine("Choose an opponent to play with.");
                int maxAINameLength = 8;
                Console.WriteLine("N  {0} Difficulty", "Name".PadRight(maxAINameLength));
                Console.WriteLine("--------------");
                for (int i = 0; i < AIs.Length; i++) {
                    Console.WriteLine("{0}{1} {2}", (i + 1 + ":").PadRight(3), 
                        AIs[i].Name.PadRight(maxAINameLength), AIs[i].Difficulty);
                }

                Console.Write("Enter a digit: ");
                int digit;
                try {
                    digit = Convert.ToInt32(Console.ReadLine()) - 1;
                    Console.WriteLine(AIs[digit].Description);
                    if (AIs[digit].Depth >= 4) {
                        Console.Write("Continue or play against an easier one? (1/2)");
                        if (Convert.ToInt32(Console.ReadLine()) != 1) {
                            digit = rand.Next(digit);
                            Console.WriteLine("You play against {0}", AIs[digit].Name);
                            Console.WriteLine(AIs[digit].Description);
                        }
                    }
                    computer = new CheckersAI(AIs[digit].Depth, AIs[digit].Accuracy,
                        AIs[digit].KingCost, AIs[digit].Aggressiveness,
                        AIs[digit].CalculateCombinations);
                }
                catch {
                    digit = rand.Next(AIs.Length - 1);
                    computer = new CheckersAI(AIs[digit].Depth, AIs[digit].Accuracy,
                        AIs[digit].KingCost, AIs[digit].Aggressiveness,
                        AIs[digit].CalculateCombinations);
                    Console.WriteLine("You play against {0}", AIs[digit].Name);
                    Console.WriteLine(AIs[digit].Description);
                }

                AIName = AIs[digit].Name;
            }

            Console.WriteLine("--------");
            Console.WriteLine("Game started");
            if (mode != 2)
                Console.WriteLine("You play as {0}", player);
            Thread.Sleep(2000);

            // If false, then the player is currently choosing a piece to move.
            // Otherwise they are choosing a move for that piece.
            bool pieceSelected = false;
            CellPos selectedPos = new CellPos(-1, -1);
            int stepNumber = 0;
            List<Move> selectedPieceMoves = new List<Move>();
            
            // DEBUG
            /* Game game = new Game(Checkerboard.FromString(10, 
                "+@+@+@+@++/" +
                "++++++++++/" +
                "+++++++++@/" +
                "@+++++++++/" +
                "+++++++++@/" +
                "@+++W+++++/" +
                "+++++++++@/" +
                "@+++++++++/" +
                "+++++++++@/" +
                "++@+@+@+++", Player.White)); */
            //
            
            Game game = new Game(new Checkerboard(10, 4)); // International checkers 
            
            while (game.GameState == GameState.InProcess) {
                // Player's turn
                if (game.PlayerToMove == player || mode == 2) {
                    Console.Clear();
                    Console.WriteLine("{0} to move", game.PlayerToMove);
                    if (!pieceSelected) {
                        DisplayBoard(game.Board, game.PlayerToMove,
                            null, null, 0,
                            game.LastMovePoints);
                        
                        if (GameMechanics.GetAllMoves(game.Board).Length == 0)
                            break;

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
                    DisplayBoard(game.Board, player, null, null,
                        0, game.LastMovePoints);

                    if (GameMechanics.GetAllMoves(game.Board).Length == 0)
                        break;
                    
                    Console.WriteLine("{0} is thinking...", AIName);
                    Thread.Sleep(500);

                    game.ClearMovePoints();
                    Move move = computer.ChooseBestMove(game.Board);
                    game.ExecuteMove(move);
                }
            }

            Console.Clear();
            DisplayBoard(game.Board, player, null,
                null, 0, game.LastMovePoints);
            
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

        private static void Help() {
            Console.WriteLine("--- HELP ---\n" +
                              "Moving:\n" +
                              "First type the letter-number notation of the cell with piece\n" +
                              "you want to move. Example: a1, b3, c5, i7 (like in chess). Then some\n" +
                              "digits and maybe letters should appear on the board. Each of them is\n" +
                              "located in a cell where you can move your piece. Enter any of them and\n" +
                              "press Enter. That\'s it! Your opponent is to make the next move!\n");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            Console.WriteLine("Board display:\n" +
                              "If the board on the top of the screen isn\'t looking good for you,\n" +
                              "go to Settings (digit 3) and change theme. You can also change\n" +
                              "characters showing checkers pieces there, if they aren\'t displayed\n" +
                              "correctly. If changing theme didn\'t help, try changing the theme\n" +
                              "of your IDE or console. (Note: if your console doesn\'t support\n" +
                              "colors, try changing theme to Black & White).\n");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            Console.WriteLine("Rules:\n" +
                              "The game mostly follows the rules of International checkers.\n" +
                              "International checkers are played on a 10x10 board. In this game,\n" +
                              "men can capture backwards and kings can move diagonally any\n" +
                              "number of cells they want. Also, a piece turns into a king only\n" +
                              "if it has FINISHED its move on the last line (kings row), and\n" +
                              "if it jumps onto the last line but can continue capturing as a\n" +
                              "man, it continues without turning into a king. If it cannot\n" +
                              "continue capturing as a man, it stops, turns into a king and\nthe move finishes.\n");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            Console.WriteLine("" +
                              "In International checkers, there are some rules declaring the\n" +
                              "game a draw, for example: if both players made 16 moves after\n" +
                              "only two kings and a man have left on the board. Sadly, many of\n" +
                              "these rules haven\'t been implemented. We apologize for it.\n" +
                              "The game is declared a draw only if two kings are left or \n" +
                              "if the players made 25 king-only moves. For more information see\n" +
                              "https://en.wikipedia.org/wiki/International_draughts\n\n" +
                              "Press any key to continue");
            Console.ReadKey();
        }

        private static void Settings(Checkerboard testBoard) {
            Console.Clear();
            DisplayBoard(testBoard, Player.White);
            
            Console.WriteLine("If the board isn't displayed correctly, change the following parameters.");
            Console.WriteLine("Note: We highly recommend to play with Light editor/console theme.");
            Console.WriteLine("Otherwise, type \"exit\" to exit Settings.");
            
            Console.WriteLine("Choose characters: ");
            Console.WriteLine(" ⛀ ⛃ Unicode (u)");
            Console.WriteLine(" O @ ASCII (a)");
            Console.Write(">>> ");
            string? sym = Console.ReadLine();
            while (String.IsNullOrEmpty(sym) && sym != "u" && sym != "a" && sym != "exit") {
                Console.WriteLine("Incorrect, try again!");
                Console.Write(">>> ");
                sym = Console.ReadLine();
            }
            if (sym == "exit") return;
            
            Console.WriteLine("Choose theme");
            ConsoleColor[][] themes = new ConsoleColor[][] {
                new[] {
                    // -- Standard --
                    ConsoleColor.White, // white cell colour
                    ConsoleColor.Gray, // black cell color
                    ConsoleColor.White, // white piece color
                    ConsoleColor.Red, // black piece color
                    ConsoleColor.Yellow, // selected white piece color
                    ConsoleColor.Blue, // selected black piece color
                    ConsoleColor.Green, // move digit color
                    ConsoleColor.Cyan // captured piece & move dot color
                },
                new[] {
                    // -- Black & White --
                    ConsoleColor.White, // white cell colour
                    ConsoleColor.Black, // black cell color
                    ConsoleColor.White, // white piece color
                    ConsoleColor.White, // black piece color
                    ConsoleColor.Yellow, // selected white piece color
                    ConsoleColor.Blue, // selected black piece color
                    ConsoleColor.Yellow, // move digit color
                    ConsoleColor.Gray // captured piece & move dot color
                },
                new[] {
                    // -- White & Black --
                    ConsoleColor.Black, // white cell colour
                    ConsoleColor.White, // black cell color
                    ConsoleColor.Black, // white piece color
                    ConsoleColor.Black, // black piece color
                    ConsoleColor.Yellow, // selected white piece color
                    ConsoleColor.Blue, // selected black piece color
                    ConsoleColor.Yellow, // move digit color
                    ConsoleColor.Gray // captured piece & move dot color
                },
                new[] {
                    // -- Marine --
                    ConsoleColor.White, // white cell colour
                    ConsoleColor.Cyan, // black cell color
                    ConsoleColor.White, // white piece color
                    ConsoleColor.DarkBlue, // black piece color
                    ConsoleColor.Green, // selected white piece color
                    ConsoleColor.DarkGreen, // selected black piece color
                    ConsoleColor.White, // move digit color
                    ConsoleColor.White // captured piece & move dot color
                },
                new [] {
                    // -- Kings --
                    ConsoleColor.Green, // white cell colour
                    ConsoleColor.White, // black cell color
                    ConsoleColor.Blue, // white piece color
                    ConsoleColor.Red, // black piece color
                    ConsoleColor.DarkBlue, // selected white piece color
                    ConsoleColor.DarkRed, // selected black piece color
                    ConsoleColor.Gray, // move digit color
                    ConsoleColor.Gray // captured piece & move dot color
                },
                new[] {
                    // -- Wood --
                    ConsoleColor.Yellow, // white cell colour
                    ConsoleColor.DarkYellow, // black cell color
                    ConsoleColor.White, // white piece color
                    ConsoleColor.Black, // black piece color
                    ConsoleColor.Blue, // selected white piece color
                    ConsoleColor.Magenta, // selected black piece color
                    ConsoleColor.Black, // move digit color
                    ConsoleColor.Black // captured piece & move dot color
                }
            };
            string[] moveNames = {
                "Standard", "std",
                "Black & White", "bw",
                "White & Black", "wb",
                "Marine", "mr" ,
                "Kings", "kg",
                "Wood", "wd"
            };

            for (int i = 0; i < themes.Length; i++) {
                Console.BackgroundColor = themes[i][0]; // white cell
                Console.Write("   ");
                Console.BackgroundColor = themes[i][1]; // black cell with white piece
                Console.ForegroundColor = themes[i][2];
                Console.Write(" {0} ", sym == "u" ? '⛂' : '@');
                Console.BackgroundColor = themes[i][0]; // white cell
                Console.Write("   ");
                Console.BackgroundColor = themes[i][1]; // black cell with black piece
                Console.ForegroundColor = themes[i][3];
                Console.Write(" {0} ", sym == "u"    // In Black & White theme,
                    ? i == 1 || i == 2 ? '⛀' : '⛂'   // all pieces are colored white
                    : i == 1 || i == 2 ? 'O' : '@'); // so they should look different
                Console.BackgroundColor = themes[i][0]; // white cell
                Console.Write("   ");
                Console.BackgroundColor = themes[i][1]; // black cell with move indicator
                Console.ForegroundColor = themes[i][6];
                Console.Write(" 1 ");
                Console.ResetColor();
                Console.WriteLine(" {0}: {1}", moveNames[2 * i], moveNames[2 * i + 1]);
            }

            // Choose theme
            Console.Write(">>> ");
            string? theme = Console.ReadLine();
            int themeNum = -1;
            while (theme != "exit") {
                for (int i = 0; i < themes.Length; i++) {
                    if (theme == moveNames[2 * i + 1]) {
                        themeNum = i;
                        break;
                    }
                }
                if (themeNum != -1) break;
                
                Console.WriteLine("Incorrect, try again!");
                Console.Write(">>> ");
                theme = Console.ReadLine();
            }
            if (theme == "exit") return;

            colors = themes[themeNum];
            if (sym == "u") {
                if (themeNum == 1 || themeNum == 2)
                    symbols = new[] { " ⛂ ", " ⛀ ", " ⛃ ", " ⛁ ", " ⛀ ", "•" };
                else symbols = new[] { " ⛂ ", " ⛂ ", " ⛃ ", " ⛃ ", " ⛀ ", "•" };
            }
            else {
                if (themeNum == 1 || themeNum == 2)
                    symbols = new[] { " @ ", " O ", "{@}", "{O}", " x ", "*" };
                else symbols = new[] { " @ ", " @ ", "{@}", "{@}", " x ", "*" };
            }
        }

        private static void About() {
            Console.WriteLine("-- CHECKERS --");
            Console.WriteLine("International checkers console game featuring my own checkers AI.");
            Console.WriteLine("© 2022 Фёдор Мамаев (Fyodor Mamayev)\n");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }

        private static void Intro() {
            // Intro
            Console.WriteLine("©         .-*=0{@b");
            Console.WriteLine("Fyodor Mamayev  q:;&");
            Console.WriteLine("2022              (0)");
            Console.WriteLine("+---+---+---+---+---+---+---+---+---+---+");
            Console.WriteLine("|   | C |   | E |   | K |   | R |   | ⛂ |");
            Console.WriteLine("+---+---+---+---+---+---+---+---+---+---+");
            Console.WriteLine("| ⛁ |   | H |   | C |   | E |   | S |   |");
            Console.WriteLine("+---+---+---+---+---+---+---+---+---+---+");
        }

        // Displays the board in the console.
        private static void DisplayBoard(Checkerboard board, Player playerSView,
            CellPos? selected = null, List<Move>? moves = null,
            int stepNumber = 0, List<CellPos>? lastMovePoints = null) {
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
                    
                    Console.BackgroundColor = (x + y) % 2 == 0 ? colors[1] : colors[0];

                    ConsoleColor whiteColor;
                    if (selected != null && selected.Item1 == x && selected.Item2 == y)
                        whiteColor = colors[4];
                    else whiteColor = colors[2];
                    ConsoleColor blackColor;
                    if (selected != null && selected.Item1 == x && selected.Item2 == y)
                        blackColor = colors[5];
                    else blackColor = colors[3];
                    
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
                            Console.Write(symbols[0]);
                            break;
                        case Square.WhiteKing:
                            Console.ForegroundColor = whiteColor;
                            Console.Write(symbols[2]);
                            break;
                        case Square.BlackMan:
                            Console.ForegroundColor = blackColor;
                            Console.Write(symbols[1]);
                            break;
                        case Square.BlackKing:
                            Console.ForegroundColor = blackColor;
                            Console.Write(symbols[3]);
                            break;
                        case Square.WhiteCaptured:
                        case Square.BlackCaptured:
                            Console.ForegroundColor = colors[7];
                            Console.Write(symbols[4]);
                            break;
                    }

                    if ((x + y) % 2 == 0 && board[x, y] == Square.Empty) {
                        Console.ForegroundColor = colors[6];
                        Console.Write(" ");
                        // Display a number meaning a move
                        bool moveFound = false;
                        if (moves != null) {
                            for (int i = 0; i < moves.Count; i++) {
                                if (x == moves[i][stepNumber].FinishX &&
                                    y == moves[i][stepNumber].FinishY) {
                                    if (i < 10) Console.Write(i);
                                    else Console.Write((char)('A' + i - 10));
                                    moveFound = true;
                                    break;
                                }
                            }
                        }

                        if (!moveFound && lastMovePoints != null) {
                            Console.ForegroundColor = colors[7];
                            // Display a dot if there is a "last move point"
                            foreach (CellPos pos in lastMovePoints) {
                                if (pos.Item1 == x && pos.Item2 == y) {
                                    moveFound = true;
                                    Console.Write(symbols[5]);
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
            // Letters
            Console.Write("   ");
            if (playerSView == Player.White) {
                for (int i = 0; i < board.Size; i++)
                    Console.Write(" {0} ", (char)(i + 'a'));
            }
            else {
                for (int i = board.Size-1; i >= 0; i--)
                    Console.Write(" {0} ", (char)(i + 'a'));
            }
            Console.WriteLine();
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
    }

    public record AIDescription(string Name, string Difficulty, String Description, int Depth,
        float Accuracy, float KingCost = 5F, float Aggressiveness = 1F,
        bool CalculateCombinations = true);
}