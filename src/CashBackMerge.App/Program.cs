using CashBackMerge.App.Configuration;
using CashBackMerge.App.Simulation;
using CashBackMerge.App.Simulation.Strategies;

var (configPath, players, strategyName, seed, outputPath) = ParseArguments(args);

var loader = new RulesLoader();
var rules = loader.Load(configPath);

var config = new CampaignConfig(
    rules.MovesLimit,
    rules.SpawnRules,
    rules.RewardRules,
    rules.MaxRewardCashback,
    rules.MaxRewardAllowedRate
    );



var strategy = CreateStrategy(strategyName, seed);

var batchSimulation = new BatchSimulation(strategy, config, seed);
var simulationResults = batchSimulation.RunSimulation(players);

var simulationStats = new SimulationStats(config, simulationResults);
var simulationReport = simulationStats.CreateSimulationReport(seed, strategy.Name);

var formatter = new ReportFormatter(simulationReport);
var report = formatter.FormatReport();
File.WriteAllText(outputPath, report);


static IMoveStrategy CreateStrategy(string strategyName, int seed)
{
    switch (strategyName)
    {
        case "random":
            return new RandomStrategy(new Random(seed));

        default:
            throw new ArgumentException($"Unknown strategy: {strategyName}");
    }
}

static (string ConfigPath, int Players, string StrategyName, int Seed, string OutputPath) ParseArguments(string[] args)
{
    if (args.Length == 0 || args[0] != "simulate")
    {
        throw new ArgumentException("Arguments must start with simulate");
    }

    string? configPath = null;
    int? players = null;
    string? strategyName = null;
    int? seed = null;
    string? outputPath = null;

    for (int i = 1; i < args.Length; i += 2)
    {
        var value = args[i + 1];
        switch (args[i])
        {
            case "--config":
                configPath = value;
                break;

            case "--seed":
                if (!int.TryParse(value, out int intSeed))
                {
                    throw new ArgumentOutOfRangeException(nameof(seed));
                }
                seed = intSeed;
                break;

            case "--players":
                if (!int.TryParse(value, out int intPlayers) || intPlayers <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(players));
                }
                players = intPlayers;
                break;

            case "--strategy":
                strategyName = value;
                break;

            case "--output":
                outputPath = value;
                break;

            default:
                throw new ArgumentException("Unknown argument: " + args[i]);
        }
    }
    return (
        configPath ?? throw new ArgumentException("--config is required"),
        players ?? throw new ArgumentException("--players is required"),
        strategyName ?? throw new ArgumentException("--strategy is required"),
        seed ?? throw new ArgumentException("--seed is required"),
        outputPath ?? throw new ArgumentException("--output is required")
    );
}