using Xunit;
using TicTacToeGame;

namespace TicTacToeGame.Tests;

public class GameLogicTests
{
    // проверка инкапсуляции в классе Cell 
    [Fact]
    public void Cell_SetMark_ShouldReturnFalseIfAlreadyMarked()
    {
        var cell = new Cell();
        
        bool firstSet = cell.SetMark(Mark.X);
        bool secondSet = cell.SetMark(Mark.O);
        
        Assert.True(firstSet);
        Assert.False(secondSet);
        Assert.Equal(Mark.X, cell.Mark);
    }

    // проверка логики победы (горизонтальная линия) в классе GameRules
    [Fact]
    public void GameRules_CheckWin_ShouldReturnTrueForHorizontalWin()
    {
        var board = new Board();
        
        board.GetCell(0, 0).SetMark(Mark.X);
        board.GetCell(0, 1).SetMark(Mark.X);
        board.GetCell(0, 2).SetMark(Mark.X);

        Assert.True(GameRules.CheckWin(board, Mark.X));
        Assert.False(GameRules.CheckWin(board, Mark.O));
    }
    
    // проверка логики ничьей (все ячейки заняты) в классе GameRules
    [Fact]
    public void GameRules_CheckDraw_ShouldReturnTrueIfBoardIsFull()
    {
        var board = new Board();
        

        Mark[,] pattern = new Mark[3, 3]
        {
            { Mark.X, Mark.O, Mark.X },
            { Mark.X, Mark.O, Mark.O },
            { Mark.O, Mark.X, Mark.X }
        };

        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                board.GetCell(r, c).SetMark(pattern[r, c]);
            }
        }

        // обнаружили ничью
        Assert.True(GameRules.CheckDraw(board));
        // что нет победителя
        Assert.False(GameRules.CheckWin(board, Mark.X));
        Assert.False(GameRules.CheckWin(board, Mark.O));
    }
}
