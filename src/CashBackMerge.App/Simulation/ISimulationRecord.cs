using CashBackMerge.App.Configuration;
namespace CashBackMerge.App.Simulation;

public interface ISimulationReport
{
    CampaignConfig Config { get; }
    int Seed { get; }
    int PlayersAmount { get; }
    string Strategy { get; }

    IReadOnlyDictionary<int, int> MaxElementDistribution { get; }
    IReadOnlyDictionary<int, int> RewardDistribution { get; }

    decimal AverageScore { get; }
    int MaxScore { get; }
    decimal MaxRewardRate { get; }
    bool IsAllowed { get; }
}