namespace TicTacToeGame;


public static class GameRules
{

    public static bool CheckWin(Board board, Mark mark)
    {
        // строки
        for (int i = 0; i < 3; i++)
        {
            if (board.GetCell(i, 0).Mark == mark && board.GetCell(i, 1).Mark == mark && board.GetCell(i, 2).Mark == mark)
                return true;
        }

        // столбцы
        for (int j = 0; j < 3; j++)
        {
            if (board.GetCell(0, j).Mark == mark && board.GetCell(1, j).Mark == mark && board.GetCell(2, j).Mark == mark)
                return true;
        }

        // проверяем по главной диагонали
        if (board.GetCell(0, 0).Mark == mark && board.GetCell(1, 1).Mark == mark && board.GetCell(2, 2).Mark == mark)
            return true;

        // проверяем побочной диагонали
        if (board.GetCell(0, 2).Mark == mark && board.GetCell(1, 1).Mark == mark && board.GetCell(2, 0).Mark == mark)
            return true;

        return false;
    }


    public static bool CheckDraw(Board board)
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (board.GetCell(i, j).Mark == Mark.None)
                    return false; // свободная ячейка
            }
        }
        return true;
    }
}
