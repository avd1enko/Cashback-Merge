using CashBackMerge.App.Configuration;
using CashBackMerge.App.Domain;
using CashBackMerge.App.Service;
using CashBackMerge.App.Simulation;
using CashBackMerge.App.Simulation.Strategies;
using CashBackMerge.App.UI;

if (args.Length == 0)
{
    throw new InvalidOperationException("Give a command");
}

if (args[0] == "play")
{
    string playConfigPath = args[2];
    int playSeed = int.Parse(args[4]);

    RunPlayMode(playConfigPath, playSeed);
    return;
}

var (configPath, compareConfigPath, players, strategyName, seed, outputPath) = ParseArguments(args);

var loader = new RulesLoader();
var rules = loader.Load(configPath);

var config = new CampaignConfig(
    rules.MovesLimit,
    rules.SpawnRules,
    rules.RewardRules,
    rules.MaxRewardCashback,
    rules.MaxRewardAllowedRate,
    rules.BoardSize
    );

CampaignConfig? compareConfig = null;
if (compareConfigPath is not null)
{
    var compareRules = loader.Load(compareConfigPath);
    compareConfig = new CampaignConfig(
        compareRules.MovesLimit,
        compareRules.SpawnRules,
        compareRules.RewardRules,
        compareRules.MaxRewardCashback,
        compareRules.MaxRewardAllowedRate,
        compareRules.BoardSize);
}

var strategy = CreateStrategy(strategyName, seed);

var batchSimulation = new BatchSimulation(strategy, config, seed);
var simulationResults = batchSimulation.RunSimulation(players);

var simulationStats = new SimulationStats(config, simulationResults);
var simulationReport = simulationStats.CreateSimulationReport(seed, strategy.Name);


ISimulationReport? compareSimulationReport = null;
if (compareConfig is not null)
{
    var compareStrategy = CreateStrategy(strategyName, seed);
    var compareBatchSimulation = new BatchSimulation(compareStrategy, compareConfig, seed);
    var compareResults = compareBatchSimulation.RunSimulation(players);
    var compareStats = new SimulationStats(compareConfig, compareResults);
    compareSimulationReport = compareStats.CreateSimulationReport(seed, compareStrategy.Name);
}

var formatter = new ReportFormatter(simulationReport);
var report = formatter.FormatReport();
if (compareSimulationReport is not null)
{
    var compareFormatter = new ReportFormatter(compareSimulationReport);
    var compareReport = compareFormatter.FormatReport();
    report += "\n---\n" + compareReport;
}

File.WriteAllText(outputPath, report);


static IMoveStrategy CreateStrategy(string strategyName, int seed)
{
    switch (strategyName)
    {
        case "random":
            return new RandomStrategy(new Random(seed));
        
        case "greedy":
            return new GreedyStrategy();

        default:
            throw new ArgumentException($"Unknown strategy: {strategyName}");
    }
}

static (string ConfigPath, string? CompareConfigPath, int Players, string StrategyName, int Seed, string OutputPath) ParseArguments(string[] args)
{
    if (args.Length == 0 || args[0] != "simulate")
    {
        throw new ArgumentException("Arguments must start with simulate");
    }

    string? configPath = null;
    string? compareConfigPath = null;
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
            
            case "--compareConfig":
                compareConfigPath = value;
                break;

            default:
                throw new ArgumentException("Unknown argument: " + args[i]);
        }
    }
    return (
        configPath ?? throw new ArgumentException("--config is required"),
        compareConfigPath,
        players ?? throw new ArgumentException("--players is required"),
        strategyName ?? throw new ArgumentException("--strategy is required"),
        seed ?? throw new ArgumentException("--seed is required"),
        outputPath ?? throw new ArgumentException("--output is required")
    );
}

static void RunPlayMode(string playConfigPath, int playSeed)
{

    var moves = new List<MoveDirection>();
    
    var playLoader = new RulesLoader();
    var playRules = playLoader.Load(playConfigPath);
    var playConfig = new CampaignConfig(
        playRules.MovesLimit,
        playRules.SpawnRules,
        playRules.RewardRules,
        playRules.MaxRewardCashback,
        playRules.MaxRewardAllowedRate,
        playRules.BoardSize);

    var runner = new GameRunner(playSeed);
    var session = runner.StartGame(playConfig);
    Console.WriteLine("Ходите: up, down, left, right \n");

    BoardDisplay.Display(session.Board);
    while (!session.IsFinished)
    {
        var input = Console.ReadLine();

        MoveDirection direction;

        switch (input)
        {
            case "up":
                direction = MoveDirection.Up;
                break;
            case "down":
                direction = MoveDirection.Down;
                break;
            case "left":
                direction = MoveDirection.Left;
                break;
            case "right":
                direction = MoveDirection.Right;
                break;
            default:
                continue;
        }

        bool moveApplied = session.RegisterMove(direction);
        if (moveApplied)
        {
            moves.Add(direction);
        }
        BoardDisplay.Display(session.Board);
        Console.WriteLine($"Осталось ходов: {session.MovesLimit - session.MovesUsed}");
        Console.WriteLine($"Ваша текущая награда: {session.InterReward}");
    }
    Console.WriteLine($"Игра завершена!");
    Console.WriteLine($"Ваша награда: {session.InterReward}");
    Console.WriteLine("");
    ReplayGame(playConfig, playSeed, moves);
}

static void ReplayGame(CampaignConfig config, int seed, List<MoveDirection> moves)
{
    var runner = new GameRunner(seed);
    var session = runner.StartGame(config);

    Console.WriteLine("Воспроизведение партии:");
    BoardDisplay.Display(session.Board);
    foreach (var move in moves)
    {
        session.RegisterMove(move);
        BoardDisplay.Display(session.Board);
    }

    Console.WriteLine($"Счет: {session.Score}");
    Console.WriteLine($"Награда: {session.Reward}");
}