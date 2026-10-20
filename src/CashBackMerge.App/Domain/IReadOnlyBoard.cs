namespace CashBackMerge.App.Domain;

public interface IReadOnlyBoard
{
    int? GetElement(int row, int col);
    int SizeOfMatrix { get; }
    List<(int Row, int Column)> GetAvailablePositions();
    bool HasAvailableMoves();
    Board Clone();
}