using CashBackMerge.App.Domain;

namespace CashBackMerge.App.UI;

public static class BoardDisplay
{
    public static void Display(IReadOnlyBoard board)
    {
        var str = "";
        for (int row = 0; row < Board.SizeOfMatrix; row++)
        {
            for (int col = 0; col < Board.SizeOfMatrix; col++)
            {
                var element = board.GetElement(row, col);
                if (element != null)
                {
                    str += $"[{element.ToString(),2}] ";
                }
                else
                {
                    str += "[  ] ";
                }
            }
            str += "\n";
        }
        Console.WriteLine(str);
    }
}