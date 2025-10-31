namespace TicTacToeGame;


public class Cell
{
    public Mark Mark { get; private set; }

    public Cell()
    {
        Mark = Mark.None;
    }

    public bool SetMark(Mark mark)
    {
        if (Mark == Mark.None)
        {
            Mark = mark;
            return true;
        }
        return false;
    }

    public override string ToString()
    {
        return Mark switch
        {
            Mark.X => "X",
            Mark.O => "O",
            _ => " "
        };
    }
}
