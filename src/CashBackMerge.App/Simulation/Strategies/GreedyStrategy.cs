using CashBackMerge.App.Domain;

namespace CashBackMerge.App.Simulation.Strategies;

public class GreedyStrategy : IMoveStrategy
{
    public string Name => "greedy";
    public MoveDirection GetMove(IReadOnlyBoard board)
    {
        int bestScore = -1;
        int bestFreeCells = -1;
        MoveDirection? bestDirection = null;
        foreach (var direction in Enum.GetValues<MoveDirection>())
        {
            var copy = board.Clone();
            
            bool changed;
            int score;

            switch (direction)
            {
                case MoveDirection.Left:
                case MoveDirection.Right:
                    (changed, score) = copy.MoveHorizontal(direction);
                    break;

                case MoveDirection.Up:
                case MoveDirection.Down:
                    (changed, score) = copy.MoveVertical(direction);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(direction));
            }
            if (!changed)
            {
                continue;
            }
            int freeCells = copy.GetAvailablePositions().Count;
            if (score > bestScore ||
                (score == bestScore && freeCells > bestFreeCells))
            {
                bestDirection = direction;
                bestScore = score;
                bestFreeCells = freeCells;
            }
        }
        return bestDirection ?? throw new InvalidOperationException("No moves");
    }
}