namespace TicTacToeGame;

public abstract class Player
{
    public string Name { get; }
    public Mark PlayerMark { get; }

    protected Player(string name, Mark mark)
    {
        Name = name;
        PlayerMark = mark;
    }


    public abstract (int row, int col) MakeMove(Board board);
}
