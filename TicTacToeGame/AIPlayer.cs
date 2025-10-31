using System;
using System.Collections.Generic;

namespace TicTacToeGame;

public class AIPlayer : Player
{
    private static readonly Random Random = new Random();

    public AIPlayer(string name, Mark mark) : base(name, mark)
    {
    }

    public override (int row, int col) MakeMove(Board board)
    {
        Console.WriteLine($"{Name} ({PlayerMark}) делает ход...");

        // Находим все свободные ячейки
        var availableMoves = new List<(int row, int col)>();
        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                if (board.GetCell(r, c).Mark == Mark.None)
                {
                    availableMoves.Add((r, c));
                }
            }
        }

        //Выбираем случайный ход из списка
        if (availableMoves.Count > 0)
        {
            int index = Random.Next(availableMoves.Count);
            (int row, int col) = availableMoves[index];

            // Имитация задержки для "размышления"
            System.Threading.Thread.Sleep(500);
            return (row, col);
        }

        // если свободных ячеек нет
        return (-1, -1);
    }
}
