namespace TicTacToeGame;

public class Board
{
    private readonly Cell[,] _cells = new Cell[3, 3];

    public Board()
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                _cells[i, j] = new Cell();
            }
        }
    }


    public Cell GetCell(int row, int col)
    {
        // проверка границ
        if (row >= 0 && row < 3 && col >= 0 && col < 3)
        {
            return _cells[row, col];
        }
        throw new ArgumentOutOfRangeException("Координаты выходят за пределы поля.");
    }


    public void Draw()
    {
        Console.WriteLine("\n  1 2 3");
        Console.WriteLine(" -------");
        for (int i = 0; i < 3; i++)
        {
            Console.Write($"{i + 1}|");
            for (int j = 0; j < 3; j++)
            {
                Console.Write($"{_cells[i, j]}|");
            }
            Console.WriteLine("\n -------");
        }
        Console.WriteLine();
    }
}
