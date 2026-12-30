using CashBackMerge.App.Configuration;
using CashBackMerge.App.Configuration.DTO;
using CashBackMerge.App.Domain;
using CashBackMerge.App.GameLogic;
using CashBackMerge.App.Simulation;
using CashBackMerge.App.Simulation.Records;

namespace CashBackMerge.Tests.Mandatory.Mr3;

/// <summary>Обязательные тесты: награды, симуляция и отчёт.</summary>
public class RewardAndSimulationTest
{
    [Fact(DisplayName = "Максимальная плитка 16% даёт награду соответствующего tier")]
    public void RewardMatchesHighestTile()
    {
        var spawnRules = new List<SpawnRule>
        {
            new(1, 1m)
        };

        var rewardRules = new List<RewardRule>
        {
            new(1, 1),
            new(2, 2),
            new(4, 4),
            new(8, 8),
            new(16, 123),
            new(32, 32)
        };

        var config = new CampaignConfig(1, spawnRules, rewardRules, 32, 0.20m, 4);
        var board = new Board();
        board.SetElement(0, 1, 16);
        var spawner = new ElementSpawner(new Random(1), config.SpawnRules);
        var session = new GameSession(board, config, spawner);

        session.RegisterMove(MoveDirection.Left);

        Assert.True(session.IsFinished);
        Assert.Equal(16, session.MaxElement);
        Assert.Equal(123, session.Reward);
    }

    [Fact(DisplayName = "Weighted random учитывает вероятности из конфига")]
    public void SpawnRespectsConfiguredProbabilities()
    {
        var spawnRules = new List<SpawnRule>
        {
            new(1, 0.85m),
            new(2, 0.15m)
        };

        var spawner = new ElementSpawner(new Random(1), spawnRules);
        int ones = 0;
        int twos = 0;

        for (int i = 0; i < 100; i++)
        {
            var board = new Board();
            spawner.Spawn(board);

            if (board.GetMaxElement() == 1)
            {
                ones++;
            }
            else
            {
                twos++;
            }
        }

        Assert.True(ones > twos);
    }

    [Fact(DisplayName = "Отчёт содержит распределение максимальных плиток и наград")]
    public void ReportContainsDistributions()
    {
        var config = new CampaignConfig(
            20,
            new List<SpawnRule> { new(1, 1m) },
            new List<RewardRule>
            {
                new(1, 1),
                new(2, 2),
                new(4, 4),
                new(8, 8),
                new(16, 16),
                new(32, 32)
            },
            32,
            0.20m, 4);

        var results = new List<GameResult>
        {
            new(10, 8, 8),
            new(20, 8, 8),
            new(30, 16, 16)
        };

        var stats = new SimulationStats(config, results);
        var simulationReport = stats.CreateSimulationReport(42, "Random");

        var report = new ReportFormatter(simulationReport).FormatReport();

        Assert.Contains("Element = 8, amount = 2", report);
        Assert.Contains("Element = 16, amount = 1", report);
        Assert.Contains("Reward = 8, amount = 2", report);
        Assert.Contains("Reward = 16, amount = 1", report);
    }

    [Fact(DisplayName = "Отчёт содержит долю игроков с максимальной наградой")]
    public void ReportContainsMaxRewardRate()
    {
        var config = new CampaignConfig(
            20,
            new List<SpawnRule> { new(1, 1m) },
            new List<RewardRule>
            {
                new(1, 1),
                new(2, 2),
                new(4, 4),
                new(8, 8),
                new(16, 16),
                new(32, 32)
            },
            32,
            0.20m, 4);

        var results = new List<GameResult>
        {
            new(10, 32, 32),
            new(20, 32, 32),
            new(30, 16, 16),
            new(40, 8, 8)
        };

        var stats = new SimulationStats(config, results);
        var simulationReport = stats.CreateSimulationReport(42, "Random");

        var report = new ReportFormatter(simulationReport).FormatReport();

        Assert.Contains($"Max reward rate = {simulationReport.MaxRewardRate}", report);
    }

    [Fact(DisplayName = "Статус OK, если actualMaxRewardRate <= maxRewardAllowedRate, иначе FAILED")]
    public void ReportStatusReflectsBusinessConstraint()
    {
        var config = new CampaignConfig(
            20,
            new List<SpawnRule> { new(1, 1m) },
            new List<RewardRule>
            {
                new(1, 1),
                new(2, 2),
                new(4, 4),
                new(8, 8),
                new(16, 16),
                new(32, 32)
            },
            32,
            0.20m, 4);

        var okResults = new List<GameResult>
        {
            new(10, 32, 32),
            new(10, 16, 16),
            new(10, 16, 16),
            new(10, 8, 8),
            new(10, 8, 8)
        };

        var failedResults = new List<GameResult>
        {
            new(10, 32, 32),
            new(10, 32, 32),
            new(10, 16, 16),
            new(10, 8, 8)
        };

        var okReport = new SimulationStats(config, okResults)
            .CreateSimulationReport(42, "Random");

        var failedReport = new SimulationStats(config, failedResults)
            .CreateSimulationReport(42, "Random");

        Assert.Contains("Status = OK", new ReportFormatter(okReport).FormatReport());
        Assert.Contains("Status = FAILED", new ReportFormatter(failedReport).FormatReport());
    }
}