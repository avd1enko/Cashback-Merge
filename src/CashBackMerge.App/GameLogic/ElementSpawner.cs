using CashBackMerge.App.Domain;

namespace CashBackMerge.App.GameLogic;

public class ElementSpawner
{
    private readonly Random _random;

    public ElementSpawner(Random random)
    {
        _random = random;
    }

    public void Spawn(Board board)
    {
        var availablePositions = board.GetAvailablePositions();
        if (availablePositions.Count == 0)
        {
            return;
        }

        var position = availablePositions[_random.Next(availablePositions.Count)];
        board.SetElement(position.Row, position.Column, 1);
    }
}