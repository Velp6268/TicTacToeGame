using System;

namespace TicTacToeGame;

public class HumanPlayer : Player
{
    public HumanPlayer(string name, Mark mark) : base(name, mark)
    {
    }

    public override (int row, int col) MakeMove(Board board)
    {
        int row = -1, col = -1;
        bool isValidInput = false;

        while (!isValidInput)
        {
            Console.WriteLine($"{Name} ({PlayerMark}), введите номер строки и столбца (например, 1 2):");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Ошибка: Введите строку и столбец.");
                continue;
            }

            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 2 || !int.TryParse(parts[0], out row) || !int.TryParse(parts[1], out col))
            {
                Console.WriteLine("Ошибка: Неверный формат ввода. Используйте два числа через пробел (от 1 до 3).");
                continue;
            }

            row--;
            col--;

            if (row < 0 || row >= 3 || col < 0 || col >= 3)
            {
                Console.WriteLine("Ошибка: Координаты должны быть от 1 до 3.");
                continue;
            }

            isValidInput = true;
        }

        return (row, col);
    }
}
