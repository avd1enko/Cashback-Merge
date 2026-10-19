using CashBackMerge.App.Domain;

namespace CashBackMerge.App.Simulation.Strategies;

public class RandomStrategy : IMoveStrategy
{
    private readonly Random _random;
    public string Name { get; }

    public RandomStrategy(Random random)
    {
        _random = random;
        Name = "Random";
    }
    
    public MoveDirection GetMove(IReadOnlyBoard board)
    {
        var directions = Enum.GetValues<MoveDirection>();
        var moveIndex = _random.Next(directions.Length);

        return directions[moveIndex];
    }


}