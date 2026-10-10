using CashBackMerge.App.Domain;

namespace CashBackMerge.Tests.Mandatory.Mr2;

/// <summary>Обязательные тесты: правила слияния плиток.</summary>
public class MergeRulesTest
{
    [Theory(DisplayName = "Сдвиг влево: строка до -> после")]
    [InlineData("1,1,.,.", "2,.,.,.")]
    [InlineData("1,1,1,.", "2,1,.,.")]
    [InlineData("1,1,1,1", "2,2,.,.")]
    [InlineData("2,2,4,4", "4,8,.,.")]
    public void RowShiftsLeftAndMerges(string before, string expected)
    {
        var board = new Board();
        var rowBefore = ParseRow(before);
        
        for (int col = 0; col < Board.SizeOfMatrix; col++)
        {
            if (rowBefore[col] != null)
            {
                board.SetElement(0, col, rowBefore[col].Value);
            }
        }
        board.MoveHorizontal(MoveDirection.Left);
        
        var expectedRow = ParseRow(expected);
        for (int col = 0; col < Board.SizeOfMatrix; col++)
        {
            Assert.Equal(expectedRow[col], board.GetElement(0, col));
        }
    }

    [Fact(DisplayName = "Одна плитка не сливается дважды за ход: [1,1,2,.] -> [2,2,.,.]")]
    public void TileDoesNotMergeTwiceInOneMove()
    {
        var board = new Board();
        var rowBefore = new List<int?>([1, 1, 2, null]);
        
        for (int col = 0; col < Board.SizeOfMatrix; col++)
        {
            if (rowBefore[col] != null)
            {
                board.SetElement(0, col, rowBefore[col].Value);
            }
        }
        board.MoveHorizontal(MoveDirection.Left);
        
        var expectedRow = new List<int?>([2, 2, null, null]);
        for (int col = 0; col < Board.SizeOfMatrix; col++)
        {
            Assert.Equal(expectedRow[col], board.GetElement(0, col));
        }
    }

    [Fact(DisplayName = "Слияние работает во всех четырёх направлениях")]
    public void MergeWorksInAllDirections()
    {
        var leftBoard = new Board();
        leftBoard.SetElement(0, 0, 1);
        leftBoard.SetElement(0, 1, 1);

        leftBoard.MoveHorizontal(MoveDirection.Left);
        Assert.Equal(2, leftBoard.GetElement(0, 0));
        Assert.Null(leftBoard.GetElement(0, 1));


        var rightBoard = new Board();
        rightBoard.SetElement(0, 2, 1);
        rightBoard.SetElement(0, 3, 1);

        rightBoard.MoveHorizontal(MoveDirection.Right);
        Assert.Null(rightBoard.GetElement(0, 2));
        Assert.Equal(2, rightBoard.GetElement(0, 3));


        var upBoard = new Board();
        upBoard.SetElement(0, 0, 1);
        upBoard.SetElement(1, 0, 1);

        upBoard.MoveVertical(MoveDirection.Up);
        Assert.Equal(2, upBoard.GetElement(0, 0));
        Assert.Null(upBoard.GetElement(1, 0));


        var downBoard = new Board();
        downBoard.SetElement(2, 0, 1);
        downBoard.SetElement(3, 0, 1);

        downBoard.MoveVertical(MoveDirection.Down);
        Assert.Null(downBoard.GetElement(2, 0));
        Assert.Equal(2, downBoard.GetElement(3, 0));
    }
    
    private static List<int?> ParseRow(string row)
    {
        var result = new List<int?>();
        foreach (var element in row.Split(','))
        {
            if (element == ".")
            {
                result.Add(null);
            }
            else
            {
                result.Add(int.Parse(element));
            }
        }
        return result;
    }
}