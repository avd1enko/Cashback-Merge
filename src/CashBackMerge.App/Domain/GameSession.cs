using CashBackMerge.App.Configuration;
using CashBackMerge.App.GameLogic;

namespace CashBackMerge.App.Domain;

public class GameSession
{
    private Board _board;
    public IReadOnlyBoard Board => _board;
    private readonly ApplyMove _applyMove;
    public int MovesLimit => Config.MovesLimit;
    public int MovesUsed { get; private set; }
    public CampaignConfig Config { get; }
    public int Score { get; private set; }
    public bool IsFinished => MovesUsed >= MovesLimit;
    private readonly ElementSpawner _elementSpawner;


    public GameSession(Board board, CampaignConfig config, ElementSpawner elementSpawner)
    {

        if (config is null)
        {
            throw new ArgumentNullException(nameof(config));
        }

        if (board is null)
        {
            throw new ArgumentNullException(nameof(board));
        }

        Config = config;
        MovesUsed = 0;
        _board = board;
        _applyMove = new ApplyMove(config, board);
        _elementSpawner = elementSpawner;
    }
    public bool RegisterMove(MoveDirection move)
    {
        if (IsFinished)
        {
            throw new InvalidOperationException("Game is finished");
        }
        (bool moveApplied, int score) = _applyMove.MoveToDirection(move);
        if (moveApplied)
        {
            MovesUsed++;
            _elementSpawner.Spawn(_board);
            Score += score;
        }
        return moveApplied;
    }
}
