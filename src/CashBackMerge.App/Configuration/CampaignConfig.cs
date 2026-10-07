namespace CashBackMerge.App.Configuration;

public class CampaignConfig
{
    public int MovesLimit { get; }
    
    public IReadOnlyList<SpawnRule> SpawnRules { get; }

    public CampaignConfig(int movesLimit, IReadOnlyList<SpawnRule> spawnRules)
    {
        if (movesLimit <= 0)
        {
            throw new ArgumentException("Moves limit must be above zero", nameof(movesLimit));
        }

        if (spawnRules == null || spawnRules.Count == 0)
        {
            throw new ArgumentException("Spawn rules must not be empty", nameof(spawnRules));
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
        
    }
    
}