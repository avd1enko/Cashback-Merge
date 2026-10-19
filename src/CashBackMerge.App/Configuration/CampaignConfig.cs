using CashBackMerge.App.Configuration.DTO;

namespace CashBackMerge.App.Configuration;

public class CampaignConfig
{
    public int MovesLimit { get; }

    public IReadOnlyList<SpawnRule> SpawnRules { get; }
    public IReadOnlyList<RewardRule> RewardRules { get; }
    public int MaxRewardCashback { get; }

    public decimal MaxRewardAllowedRate { get; }

    public CampaignConfig(int movesLimit, IReadOnlyList<SpawnRule> spawnRules,  IReadOnlyList<RewardRule> rewardRules, int maxRewardCashback, decimal maxRewardAllowedRate)
    {
        if (movesLimit <= 0)
        {
            throw new ArgumentException("Moves limit must be above zero", nameof(movesLimit));
        }
        
        if (rewardRules == null || rewardRules.Count == 0)
        {
            throw new ArgumentException("Reward rules must not be empty", nameof(rewardRules));
        }
        
        if (spawnRules == null || spawnRules.Count == 0)
        {
            throw new ArgumentException("Spawn rules must not be empty", nameof(spawnRules));
        }
        if (maxRewardCashback <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxRewardCashback));
        }

        if (maxRewardAllowedRate < 0 || maxRewardAllowedRate > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxRewardAllowedRate));
        }
        decimal probability = 0m;
        foreach (var spawnRule in spawnRules)
        {
            probability += spawnRule.Probability;
        }

        if (probability != 1)
        {
            throw new ArgumentException("Total probability of all rules must equal 1", nameof(spawnRules));
        }

        SpawnRules = spawnRules.ToList().AsReadOnly();
        MovesLimit = movesLimit;
        RewardRules = rewardRules;
        MaxRewardAllowedRate = maxRewardAllowedRate;
        MaxRewardCashback = maxRewardCashback;

    }

}