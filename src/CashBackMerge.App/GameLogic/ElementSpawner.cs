using CashBackMerge.App.Configuration;
using CashBackMerge.App.Domain;

namespace CashBackMerge.App.GameLogic;

public class ElementSpawner
{
    private readonly Random _random;
    private readonly IReadOnlyList<SpawnRule> _spawnRules;

    public ElementSpawner(Random random, IReadOnlyList<SpawnRule> spawnRules)
    {
        _random = random;
        _spawnRules = spawnRules;
    }

    public void Spawn(Board board)
    {
        var availablePositions = board.GetAvailablePositions();
        if (availablePositions.Count == 0)
        {
            return;
        }

        var cashbackValue = ReturnRandomCashback();
        var position = availablePositions[_random.Next(availablePositions.Count)];
        board.SetElement(position.Row, position.Column, cashbackValue);
    }

    private int ReturnRandomCashback()
    {
        var randomProbability = (decimal)_random.NextDouble();
        decimal configProbabilities = 0m;

        foreach (var spawnRule in _spawnRules)
        {
            configProbabilities += spawnRule.Probability;
            if (configProbabilities < randomProbability)
            {
                continue;
            }
            else
            {
                return spawnRule.Cashback;
            }
        }
        throw new InvalidOperationException("Not able to discover probability");
    }
}