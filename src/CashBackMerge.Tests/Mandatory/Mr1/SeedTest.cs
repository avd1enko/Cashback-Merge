using CashBackMerge.App.Configuration;
using CashBackMerge.App.Configuration.DTO;
using CashBackMerge.App.Domain;
using CashBackMerge.App.Service;
using CashBackMerge.App.Simulation;
using CashBackMerge.App.Simulation.Strategies;

namespace CashBackMerge.Tests.Mandatory.Mr1;

/// <summary>Обязательные тесты: воспроизводимость по seed.</summary>
public class SeedTest
{
    [Fact(DisplayName = "Одинаковый конфиг и seed дают одинаковое начальное поле")]
    public void SameConfigAndSeedProduceSameInitialBoard()
    {
        var spawnRules = new List<SpawnRule> { new(1, 0.85m), new(2, 0.15m) };
        var rewardRules = new List<RewardRule>
        {
            new(1, 1),
            new(2, 2),
            new(4, 4),
            new(8, 8),
            new(16, 16),
            new(32, 32)
        };
        var config = new CampaignConfig(20, spawnRules, rewardRules, 32, 0.20m, 4);

        var firstGame = new GameRunner(8).StartGame(config);
        var secondGame = new GameRunner(8).StartGame(config);

        for (int row = 0; row < firstGame.Board.SizeOfMatrix; row++)
        {
            for (int col = 0; col < firstGame.Board.SizeOfMatrix; col++)
            {
                Assert.Equal(
                    firstGame.Board.GetElement(row, col),
                    secondGame.Board.GetElement(row, col));
            }
        }
    }

    [Fact(DisplayName = "Одинаковый конфиг, seed и стратегия дают одинаковый отчёт симуляции")]
    public void SameInputsProduceSameSimulationReport()
    {
        var spawnRules = new List<SpawnRule> { new(1, 0.85m), new(2, 0.15m) };
        var rewardRules = new List<RewardRule>
        {
            new(1, 1),
            new(2, 2),
            new(4, 4),
            new(8, 8),
            new(16, 16),
            new(32, 32)
        };
        var config = new CampaignConfig(20, spawnRules, rewardRules, 32, 0.20m, 4);
        int seed = 44;
        int players = 1000;

        var strategy1 = new RandomStrategy(new Random(seed));
        var batchSimulation1 = new BatchSimulation(strategy1, config, seed);
        var result1 = batchSimulation1.RunSimulation(players);

        var strategy2 = new RandomStrategy(new Random(seed));
        var batchSimulation2 = new BatchSimulation(strategy2, config, seed);
        var result2 = batchSimulation2.RunSimulation(players);

        Assert.Equal(result1, result2);
    }
}