namespace CashBackMerge.App.Domain;

public interface IReadOnlyBoard
{
    int? GetElement(int row, int col);
    List<(int Row, int Column)> GetAvailablePositions();
    bool HasAvailableMoves();
    Board Clone();
}