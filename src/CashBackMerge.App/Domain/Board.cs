namespace CashBackMerge.App.Domain;

public class Board
{
    public const int SizeOfMatrix = 4;
    private readonly int?[ , ] _matrix = new int?[SizeOfMatrix, SizeOfMatrix];

    public int? GetElement(int row, int column)
    {
        ValidatePosition(row, column);
        return _matrix[row, column];
    }

    public void SetElement(int row, int column, int element)
    {
        ValidatePosition(row, column);
        if (_matrix[row, column] == null)
        {
            _matrix[row, column] = element;
        }
        else
        {
            throw new InvalidOperationException("Cell is already busy");
        }
    }

    private void ValidatePosition(int row, int column)
    {
        if (row < 0 || row >= _matrix.GetLength(0))
        {
            throw new ArgumentOutOfRangeException(nameof(row));
        }
        if (column < 0 || column >= _matrix.GetLength(1))
        {
            throw new ArgumentOutOfRangeException(nameof(column));
        }
    }
    
    public List<(int Row, int Column)> GetAvailablePositions()
    {
        var result = new List<(int Row, int Column)>();
        for (int row = 0; row < _matrix.GetLength(0); row++)
        {
            for (int col = 0; col < _matrix.GetLength(1); col++)
            {
                if (_matrix[row, col] is null)
                {
                    result.Add((row, col));
                }
            }
        }
        return result;
    }
}