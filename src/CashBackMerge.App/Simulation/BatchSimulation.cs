using CashBackMerge.App.Configuration;
using CashBackMerge.App.Domain;
using CashBackMerge.App.Service;
using CashBackMerge.App.Simulation.Records;
using CashBackMerge.App.Simulation.Strategies;


namespace CashBackMerge.App.Simulation;

public class BatchSimulation
{
    private readonly IMoveStrategy _moveStrategy;
    private readonly CampaignConfig _config;
    private readonly int _seed;
    private readonly Random _random;

    public BatchSimulation(IMoveStrategy moveStrategy, CampaignConfig config, int seed)
    {
        _moveStrategy = moveStrategy;
        _config = config;
        _seed = seed;
        _random = new Random(_seed);
    }

    private GameResult RunGame(GameSession session)
    {
        while (!session.IsFinished)
        {
            var direction = _moveStrategy.GetMove(session.Board);
            session.RegisterMove(direction);
        }
        int maxElement = session.MaxElement ?? throw new InvalidOperationException("Game finished without max element");
        return new GameResult(session.Score, maxElement, session.Reward);
    }

    public IReadOnlyList<GameResult> RunSimulation(int players)
    {
        var gameResults = new List<GameResult>();
        for (int i = 0; i < players; i++)
        {
            var runner = new GameRunner(_random.Next());
            var session = runner.StartGame(_config);
            gameResults.Add(RunGame(session));
        }
        return gameResults;
    }
}