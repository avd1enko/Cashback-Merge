namespace CashBackMerge.App.Configuration.DTO;

public sealed class CampaignRules
{
    public int MovesLimit { get; init; }

    public List<SpawnRule> SpawnRules { get; init; } = [];
}