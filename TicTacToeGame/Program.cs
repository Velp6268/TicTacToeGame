using System;
using TicTacToeGame;

public class Program
{
    public static void Main(string[] args)
    {
        Player playerX = new HumanPlayer("Игрок 1", Mark.X);
        Player playerO = new AIPlayer("Компьютер", Mark.O);
        // Player playerO = new HumanPlayer("Игрок 2", Mark.O); // 2 игрок вместо рандома

        Game game = new Game(playerX, playerO);
        game.Start();
    }
}
