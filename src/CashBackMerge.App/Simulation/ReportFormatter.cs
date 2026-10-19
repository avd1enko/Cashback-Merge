using System.Text;
namespace CashBackMerge.App.Simulation;

public class ReportFormatter
{
    private readonly ISimulationReport _simulationReport;

    public ReportFormatter(ISimulationReport simulationReport)
    {
        _simulationReport = simulationReport;
    }

    public string FormatReport()
    {
        var builder = new StringBuilder();
        builder.AppendLine("# Batch simulation report");
        
        builder.AppendLine("## Config");
        builder.AppendLine($"Moves limit:{_simulationReport.Config.MovesLimit}");
        builder.AppendLine($"Max allowed reward rate:{_simulationReport.Config.MaxRewardAllowedRate}");
        builder.AppendLine($"Max cashback:{_simulationReport.Config.MaxRewardCashback}");
        
        builder.AppendLine("## Simulation");
        builder.AppendLine($"Seed = {_simulationReport.Seed}");
        builder.AppendLine($"Players amount = {_simulationReport.PlayersAmount}");
        builder.AppendLine($"Strategy = {_simulationReport.Strategy}");
        builder.AppendLine($"Average score = {_simulationReport.AverageScore}");
        builder.AppendLine($"Max score = {_simulationReport.MaxScore}");
        builder.AppendLine($"Max reward rate = {_simulationReport.MaxRewardRate}");
        builder.AppendLine($"Status = {(_simulationReport.IsAllowed ? "OK" : "FAILED")}");
        
        builder.AppendLine("## Spawn rules");
        foreach (var rule in _simulationReport.Config.SpawnRules)
        {
            builder.AppendLine($"Cashback = {rule.Cashback}, probability = {rule.Probability}");
        }
        builder.AppendLine("## Reward rules");
        foreach (var rule in _simulationReport.Config.RewardRules)
        {
            builder.AppendLine($"Cashback = {rule.Cashback}, RewardValue = {rule.MaxValue}");
        }
        
        builder.AppendLine("## Distribution of max element");
        foreach (var rule in _simulationReport.MaxElementDistribution)
        {
            builder.AppendLine($"Element = {rule.Key}, amount = {rule.Value}");
        }
        builder.AppendLine("## Distribution of reward");
        foreach (var rule in _simulationReport.RewardDistribution)
        {
            builder.AppendLine($"Reward = {rule.Key}, amount = {rule.Value}");
        }
        return builder.ToString();
    }
}