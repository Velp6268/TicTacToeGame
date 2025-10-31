using System;

namespace TicTacToeGame;

public class Game
{
    private readonly Board _board;
    private readonly Player _player1;
    private readonly Player _player2;
    private Player _currentPlayer;
    private bool _isGameOver;

    public Game(Player player1, Player player2)
    {
        _board = new Board();
        _player1 = player1;
        _player2 = player2;
        _currentPlayer = player1;
        _isGameOver = false;
    }

    public void Start()
    {
        Console.WriteLine("Игра Крестики-нолики началась!");
        Console.WriteLine($"{_player1.Name} играет за X, {_player2.Name} играет за O.");

        while (!_isGameOver)
        {
            _board.Draw();
            ProcessTurn();
            CheckGameState();
            if (!_isGameOver)
            {
                SwitchPlayer();
            }
        }

        _board.Draw();
        DisplayResult();
    }

    private void ProcessTurn()
    {
        bool moveMade = false;
        while (!moveMade)
        {
            try
            {
                (int row, int col) = _currentPlayer.MakeMove(_board);
                Cell targetCell = _board.GetCell(row, col);

                if (targetCell.SetMark(_currentPlayer.PlayerMark))
                {
                    moveMade = true;
                }
                else
                {
                    Console.WriteLine("Эта ячейка уже занята. Попробуйте еще раз.");
                }
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message} Попробуйте еще раз.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Непредвиденная ошибка: {ex.Message}");
            }
        }
    }

    private void CheckGameState()
    {
        if (GameRules.CheckWin(_board, _currentPlayer.PlayerMark))
        {
            _isGameOver = true;
        }
        else if (GameRules.CheckDraw(_board))
        {
            _isGameOver = true;
        }
    }

    private void SwitchPlayer()
    {
        _currentPlayer = (_currentPlayer == _player1) ? _player2 : _player1;
    }

    private void DisplayResult()
    {
        if (GameRules.CheckWin(_board, _currentPlayer.PlayerMark))
        {
            Console.WriteLine($"\n*** ПОБЕДА! Игрок {_currentPlayer.Name} ({_currentPlayer.PlayerMark}) выиграл! ***\n");
        }
        else
        {
            Console.WriteLine("\n*** НИЧЬЯ! Игра окончена. ***\n");
        }
    }
}
