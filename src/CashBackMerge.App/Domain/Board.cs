using CashBackMerge.App.GameLogic;

namespace CashBackMerge.App.Domain;

public class Board : IReadOnlyBoard
{
    public int SizeOfMatrix { get; }

    private readonly int?[,] _matrix;

    public Board(int size = 4)
    {
        if (size < 2)
        {
            throw new ArgumentOutOfRangeException(
                nameof(size), "Board size must be at least 2");
        }

        SizeOfMatrix = size;
        _matrix = new int?[size, size];
    }

    public int? GetElement(int row, int column)
    {
        ValidatePosition(row, column);
        return _matrix[row, column];
    }

    public void SetElement(int row, int column, int element)
    {
        if (element <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(element));
        }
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

    public int GetMaxElement()
    {
        int max = 0;
        for (int row = 0; row < SizeOfMatrix; row++)
        {
            for (int col = 0; col < SizeOfMatrix; col++)
            {
                if (_matrix[row, col] != null && _matrix[row, col].Value > max)
                {
                    max = _matrix[row, col]!.Value;
                }
            }
        }
        return max;
    }
    public (bool changed, int score) MoveHorizontal(MoveDirection move)
    {
        bool changed = false;
        int score = 0;

        for (int row = 0; row < SizeOfMatrix; row++)
        {
            var rowList = new List<int?>();
            for (int col = 0; col < SizeOfMatrix; col++)
            {
                var elem = GetElement(row, col);
                if (elem != null)
                {
                    rowList.Add(elem.Value);
                }
            }
            if (!rowList.Any())
            {
                continue;
            }
            int scoreDelta = 0;
            switch (move)
            {
                case MoveDirection.Left:
                    (rowList, scoreDelta) = MergeLogic.MergeToStart(rowList, SizeOfMatrix);
                    score += scoreDelta;
                    break;
                case MoveDirection.Right:
                    (rowList, scoreDelta) = MergeLogic.MergeToEnd(rowList, SizeOfMatrix);
                    score += scoreDelta;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(move));
            }
            if (ReplaceRow(rowList, row))
            {
                changed = true;
            }
        }
        return (changed, score);
    }

    private bool ReplaceRow(List<int?> rowList, int rowIndex)
    {
        ValidateLine(rowList, rowIndex);
        bool changed = false;
        for (int i = 0; i < SizeOfMatrix; i++)
        {
            if (_matrix[rowIndex, i] != rowList[i])
            {
                changed = true;
            }
            _matrix[rowIndex, i] = rowList[i];
        }
        return changed;
    }

    private void ValidateLine(List<int?> lineList, int lineIndex)
    {
        if (lineList.Count != SizeOfMatrix)
        {
            throw new ArgumentOutOfRangeException(nameof(lineList));
        }

        if (lineIndex < 0 || lineIndex >= SizeOfMatrix)
        {
            throw new ArgumentOutOfRangeException(nameof(lineIndex));
        }
    }


    public (bool changed, int score) MoveVertical(MoveDirection move)
    {
        bool changed = false;
        int score = 0;
        for (int col = 0; col < SizeOfMatrix; col++)
        {
            var colList = new List<int?>();
            for (int row = 0; row < SizeOfMatrix; row++)
            {
                var elem = GetElement(row, col);
                if (elem != null)
                {
                    colList.Add(elem.Value);
                }
            }
            if (!colList.Any())
            {
                continue;
            }

            int scoreDelta = 0;
            switch (move)
            {
                case MoveDirection.Up:
                    (colList, scoreDelta) = MergeLogic.MergeToStart(colList, SizeOfMatrix);
                    score += scoreDelta;
                    break;
                case MoveDirection.Down:
                    (colList, scoreDelta) = MergeLogic.MergeToEnd(colList, SizeOfMatrix);
                    score += scoreDelta;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(move));
            }
            if (ReplaceColumn(colList, col))
            {
                changed = true;
            }

        }
        return (changed, score);
    }
    private bool ReplaceColumn(List<int?> colList, int colIndex)
    {
        ValidateLine(colList, colIndex);
        bool changed = false;

        for (int i = 0; i < SizeOfMatrix; i++)
        {
            if (_matrix[i, colIndex] != colList[i])
            {
                changed = true;
            }
            _matrix[i, colIndex] = colList[i];
        }
        return changed;
    }

    public bool HasAvailableMoves()
    {
        if (GetAvailablePositions().Count > 0)
        {
            return true;
        }

        for (int row = 0; row < _matrix.GetLength(0); row++)
        {
            for (int col = 0; col < _matrix.GetLength(1); col++)
            {
                if (col + 1 < _matrix.GetLength(1) && _matrix[row, col] == _matrix[row, col + 1])
                {
                    return true;
                }
                if (row + 1 < _matrix.GetLength(0) && _matrix[row, col] == _matrix[row + 1, col])
                {
                    return true;
                }
            }
        }
        return false;
    }


    public Board Clone()
    {
        var copy = new Board(SizeOfMatrix);
        for (int row = 0; row < SizeOfMatrix; row++)
        {
            for (int col = 0; col < SizeOfMatrix; col++)
            {
                copy._matrix[row, col] = _matrix[row, col];
            }
        }
        return copy;
    }
}