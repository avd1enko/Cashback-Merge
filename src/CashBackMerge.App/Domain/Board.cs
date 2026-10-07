namespace CashBackMerge.App.Domain;

public class Board
{
    private readonly int?[ , ] _matrix = new int?[4, 4];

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

}