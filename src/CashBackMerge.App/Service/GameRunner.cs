using CashBackMerge.App.Domain;
using CashBackMerge.App.Configuration;
using CashBackMerge.App.GameLogic;

namespace CashBackMerge.App.Service;

public class GameRunner
{
    public int Seed { get; }
    private readonly Random _random;

    public GameRunner(int? seed = null)
    {
        Seed = seed ?? Random.Shared.Next();
        _random = new Random(Seed);
    }

    public GameSession StartGame(CampaignConfig config)
    {
        var board = new Board(config.BoardSize);
        var elementSpawner = new ElementSpawner(_random, config.SpawnRules);
        for (int i = 0; i < 2; i++)
        {
            elementSpawner.Spawn(board);
        }

        return new GameSession(board, config, elementSpawner);
    }
}