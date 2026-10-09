using CashBackMerge.App.Configuration;

namespace CashBackMerge.Tests.Mandatory.Mr1;

/// <summary>Обязательные тесты: конфиг кампании.</summary>
public class ConfigValidationTest
{
    [Fact(DisplayName = "Валидный конфиг принимается")]
    public void ValidConfigIsAccepted()
    {
        var spawnRules = new List<SpawnRule> { new(1, 0.85m), new(2, 0.15m)};
        var config = new CampaignConfig(20, spawnRules);
        
        Assert.Equal(20, config.MovesLimit);
        Assert.Equal(2, config.SpawnRules.Count);
    }

    [Fact(DisplayName = "Сумма вероятностей spawn-правил не равна 1 — конфиг отклоняется")]
    public void ProbabilitiesNotSummingToOneAreRejected()
    {
        var spawnRules = new List<SpawnRule> { new(1, 0.85m), new(2, 0.85m)};
        
        Assert.Throws<ArgumentException>(() => new CampaignConfig(20, spawnRules));
    }

    [Theory(DisplayName = "movesLimit <= 0 — конфиг отклоняется")]
    [InlineData(0)]
    [InlineData(-1)]
    public void NonPositiveMovesLimitIsRejected(int movesLimit)
    {
        var spawnRules = new List<SpawnRule> { new(1, 0.85m), new(2, 0.15m)};
        
        Assert.Throws<ArgumentException>(() => new CampaignConfig(movesLimit, spawnRules));
    }

    [Fact(DisplayName = "Пустой список spawn-правил — конфиг отклоняется")]
    public void EmptySpawnRulesAreRejected()
    {
        var spawnRules = new List<SpawnRule> {};
        
        Assert.Throws<ArgumentException>(() => new CampaignConfig(20, spawnRules));
    }
}