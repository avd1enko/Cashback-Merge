using CashBackMerge.App.Configuration;
using CashBackMerge.App.Simulation.Records;

namespace CashBackMerge.App.Simulation;

public class SimulationStats
{
    private readonly CampaignConfig _config;
    private readonly IReadOnlyList<GameResult> _results;

    public SimulationStats(CampaignConfig config, IReadOnlyList<GameResult> results)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(results);
        
        if (results.Count <= 0)
        {
            throw new ArgumentException("Results cannot be empty",nameof(results));
        }

        _config = config;
        _results = results;
    }

    private decimal CalculateMaxRewardRate()
    {
        return _results.Count(result => result.Reward == _config.MaxRewardCashback) / (decimal)_results.Count;
    }

    private (int, decimal) GetMaxAndAverageScore()
    {
        int maxScore = 0;
        decimal averageScore = 0;
        foreach (var result in _results)
        {
            averageScore += result.Score;
            if (result.Score > maxScore)
            {
                maxScore = result.Score;
            }
        }
        return (maxScore, averageScore/_results.Count);
    }

    private Dictionary<int, int> CalculateMaxElementDistribution()
    {
        return _results.GroupBy(res => res.MaxElement)
            .ToDictionary(group => group.Key, group => group.Count());
    }
    private Dictionary<int, int> CalculateRewardDistribution()
    {
        return _results.GroupBy(res => res.Reward)
            .ToDictionary(group => group.Key, group => group.Count());
    }

    public ISimulationReport CreateSimulationReport(int seed, string strategyName)
    {
        var maxAndAverageScore = GetMaxAndAverageScore();
        var maxScore = maxAndAverageScore.Item1;
        var averageScore = maxAndAverageScore.Item2;
        var maxRewardRate = CalculateMaxRewardRate();
        bool isAllowed = maxRewardRate <= _config.MaxRewardAllowedRate;
        int playersAmount = _results.Count;
        
        return new SimulationRecord(
            _config,
            seed,
            playersAmount,
            strategyName,
            CalculateMaxElementDistribution(),
            CalculateRewardDistribution(),
            averageScore,
            maxScore,
            maxRewardRate,
            isAllowed);
    }
    
    private record SimulationRecord(
        CampaignConfig Config,
        int Seed,
        int PlayersAmount,
        string Strategy,
        IReadOnlyDictionary<int, int> MaxElementDistribution,
        IReadOnlyDictionary<int, int> RewardDistribution,
        decimal AverageScore,
        int MaxScore,
        decimal MaxRewardRate,
        bool IsAllowed)
        : ISimulationReport;
}