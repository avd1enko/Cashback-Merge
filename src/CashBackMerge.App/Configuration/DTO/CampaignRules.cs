namespace CashBackMerge.App.Configuration.DTO;

public sealed class CampaignRules
{
    public int MovesLimit { get; init; }
    public List<SpawnRule> SpawnRules { get; init; } = [];
    public List<RewardRule> RewardRules { get; init; } = [];
    public int MaxRewardCashback { get; init; }
    public decimal MaxRewardAllowedRate { get; init; }
    public int BoardSize { get; init; } = 4;
}