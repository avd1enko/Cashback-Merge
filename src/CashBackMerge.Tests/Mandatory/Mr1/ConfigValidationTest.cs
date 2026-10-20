using CashBackMerge.App.Configuration;
using CashBackMerge.App.Configuration.DTO;

namespace CashBackMerge.Tests.Mandatory.Mr1;

/// <summary>Обязательные тесты: конфиг кампании.</summary>
public class ConfigValidationTest
{
    [Fact(DisplayName = "Валидный конфиг принимается")]
    public void ValidConfigIsAccepted()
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

        Assert.Equal(20, config.MovesLimit);
        Assert.Equal(2, config.SpawnRules.Count);
    }

    [Fact(DisplayName = "Сумма вероятностей spawn-правил не равна 1 — конфиг отклоняется")]
    public void ProbabilitiesNotSummingToOneAreRejected()
    {
        var spawnRules = new List<SpawnRule> { new(1, 0.85m), new(2, 0.85m) };
        var rewardRules = new List<RewardRule>
        {
            new(1, 1),
            new(2, 2),
            new(4, 4),
            new(8, 8),
            new(16, 16),
            new(32, 32)
        };
        Assert.Throws<ArgumentException>(() => new CampaignConfig(20, spawnRules, rewardRules, 32, 0.20m, 4));
    }

    [Theory(DisplayName = "movesLimit <= 0 — конфиг отклоняется")]
    [InlineData(0)]
    [InlineData(-1)]
    public void NonPositiveMovesLimitIsRejected(int movesLimit)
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
        Assert.Throws<ArgumentException>(() => new CampaignConfig(movesLimit, spawnRules, rewardRules, 32, 0.20m, 4));
    }

    [Fact(DisplayName = "Пустой список spawn-правил — конфиг отклоняется")]
    public void EmptySpawnRulesAreRejected()
    {
        var spawnRules = new List<SpawnRule> { };
        var rewardRules = new List<RewardRule>
        {
            new(1, 1),
            new(2, 2),
            new(4, 4),
            new(8, 8),
            new(16, 16),
            new(32, 32)
        };
        Assert.Throws<ArgumentException>(() => new CampaignConfig(20, spawnRules, rewardRules, 32, 0.20m, 4));
    }
}