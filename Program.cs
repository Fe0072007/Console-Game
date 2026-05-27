using System;
using System.Runtime.InteropServices;

namespace WumpusGame
{

    class Program
    {
        public static void Main(string[] args)
        {
            int boardDimension = GetBoardDimension();
            var board = BuildBoard(boardDimension);
            SpawnEntities(boardDimension, board);
        }
        public static int GetBoardDimension()
        {
            Console.Clear();
            Console.WriteLine("Informe a dimensão do tabuleiro:");
            int dimension = int.Parse(Console.ReadLine());
            return dimension;
        }
        public static string[,] BuildBoard(int BoardDimension)
        {
            var board = new string[BoardDimension, BoardDimension];


            for (int i = 0; i < BoardDimension; i++)
            {
                for (int j = 0; j < BoardDimension; j++)
                {
                    if (i == 0 || i == BoardDimension - 1 || j == 0 || j == BoardDimension - 1)
                    {
                        board[i, j] = "#";
                    }
                    else
                    {
                        board[i, j] = " ";
                    }
                }
            }
            return board;
        }

        public static void SpawnEntities(int BoardDimension, string[,] board)
        {
            int xPlayer = RandomNum(BoardDimension);
            int yPlayer = RandomNum(BoardDimension);

            int xGold = RandomNum(BoardDimension);
            int yGold = RandomNum(BoardDimension);

            int xEnemy = RandomNum(BoardDimension);
            int yEnemy = RandomNum(BoardDimension);

            bool playerOnGold = xPlayer == xGold && yPlayer == yGold;
            bool playerOnEnemy = xPlayer == xEnemy && yPlayer == yEnemy;

            if (playerOnGold || playerOnEnemy)
            {
                SpawnEntities(BoardDimension, board);
            }

            board[xPlayer, yPlayer] = "P";
            board[xGold, yGold] = "G";
            board[xEnemy, yEnemy] = "W";

            DrawBoard(BoardDimension, board);
            MovePlayer(BoardDimension, xPlayer, yPlayer, xGold, yGold, xEnemy, yEnemy, board, 1000);
        }
        public static void DrawBoard(int BoardDimension, string[,] board)
        {
            Console.Clear();

            for (int i = 0; i < BoardDimension; i++)
            {
                for (int j = 0; j < BoardDimension; j++)
                {
                    Console.Write(board[i, j]);
                }
                Console.Write("\n");
            }
        }
        public static int RandomNum(int BoardDimension)
        {
            Random num = new Random();
            return num.Next(1, BoardDimension - 1);
        }
        public static void MovePlayer(int BoardDimension, int XPlayer, int YPlayer, int XGold, int YGold, int XEnemy, int YEnemy, string[,] board, int Points)
        {
            Points -= 1;
            Console.WriteLine(@$"Selecione o movimento desejado:
1 - Andar para cima
2 - Andar para a direita
3 - Andar para baixo
4 - Andar para a esquerda
Posição({XPlayer},{YPlayer})
");

            var option = short.Parse(Console.ReadLine());
            int newXPlayer = 0;
            int newYPlayer = 0;
            int newXEnemy = 0;
            int newYEnemy = 0;


            switch (option)
            {
                case 1:
                    newXPlayer = XPlayer - 1;
                    newYPlayer = YPlayer;
                    break;
                case 2:
                    newYPlayer = YPlayer + 1;
                    newXPlayer = XPlayer;
                    break;
                case 3:
                    newXPlayer = XPlayer + 1;
                    newYPlayer = YPlayer;
                    break;
                case 4:
                    newYPlayer = YPlayer - 1;
                    newXPlayer = XPlayer;
                    break;
                default:
                    DrawBoard(BoardDimension, board);
                    MovePlayer(BoardDimension,
                    XPlayer,
                    YPlayer,
                    XGold,
                    YGold,
                    XEnemy,
                    YEnemy,
                    board,
                    Points);
                    break;
            }

            int rangeX = XEnemy - XPlayer;
            int rangeY = YEnemy - YPlayer;

            if (Math.Abs(rangeX) > Math.Abs(rangeY))
            {
                if (rangeX > 0)
                {
                    newXEnemy = XEnemy - 1;
                    newYEnemy = YEnemy;
                }
                else
                {
                    newXEnemy = XEnemy + 1;
                    newYEnemy = YEnemy;
                }
            }
            else if (Math.Abs(rangeY) > Math.Abs(rangeX))
            {
                if (rangeY > 0)
                {
                    newYEnemy = YEnemy - 1;
                    newXEnemy = XEnemy;
                }
                else
                {
                    newYEnemy = YEnemy + 1;
                    newXEnemy = XEnemy;
                }
            }
            else
            {
                Random randomMove = new Random();
                int axis = randomMove.Next(0, 2);
                if (axis == 0)
                {
                    newXEnemy = XEnemy - Math.Sign(rangeX);
                    newYEnemy = YEnemy;
                }
                else
                {
                    newYEnemy = YEnemy - Math.Sign(rangeY);
                    newXEnemy = XEnemy;
                }
            }
            bool wallColision = newYPlayer == 0 ||
            newYPlayer == BoardDimension - 1 ||
            newXPlayer == 0 ||
            newXPlayer == BoardDimension - 1;

            if (wallColision)
            {
                DrawBoard(BoardDimension, board);
                MovePlayer(BoardDimension, newXPlayer, newYPlayer, XGold, YGold, newXEnemy, newYEnemy, board, Points);
            }
            else
            {
                board[XPlayer, YPlayer] = " ";
                board[newXPlayer, newYPlayer] = "P";
            }
            board[XEnemy, YEnemy] = " ";
            board[newXEnemy, newYEnemy] = "W";
            bool winGame = newYPlayer == YGold && newXPlayer == XGold;
            bool loseGame = newYPlayer == newYEnemy && newXPlayer == newXEnemy;

            if (winGame)
            {
                Console.Clear();
                Console.WriteLine("Você ganhou! Parabéns!");
                Console.WriteLine($"Pontuação: {Points}");
                Environment.Exit(0);
            }
            else if (loseGame)
            {
                Console.Clear();
                Console.WriteLine("Você perdeu! Deseja tentar novamente?");
                Console.WriteLine(@"1 - Sim
2 - Não");
                short proceed = short.Parse(Console.ReadLine());

                switch (proceed)
                {
                    case 1:
                        string[,] cleanBoard = ClearBoard(newXPlayer, newYPlayer, XGold, YGold, newXEnemy, newYEnemy, board);
                        SpawnEntities(BoardDimension, board);
                        break;
                    case 2:
                        Environment.Exit(0);
                        break;
                    default:
                        Console.Clear();
                        Console.WriteLine("Você perdeu! Deseja tentar novamente?");
                        Console.WriteLine(@"1 - Sim
2 - Não");
                        break;

                }
            }
            else
            {
                DrawBoard(BoardDimension, board);
                MovePlayer(BoardDimension, newXPlayer, newYPlayer, XGold, YGold, newXEnemy, newYEnemy, board, Points);
            }
        }
        public static string[,] ClearBoard(int XPlayer, int YPlayer, int XGold, int YGold, int XEnemy, int YEnemy, string[,] board)
        {
            board[XPlayer, YPlayer] = " ";
            board[XGold, YGold] = " ";
            board[XEnemy, YEnemy] = " ";
            return board;

        }
    }

}