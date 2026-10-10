using CashBackMerge.App.Configuration;
using CashBackMerge.App.GameLogic;

namespace CashBackMerge.App.Domain;

public class GameSession
{
    public Board Board { get; }
    private readonly ApplyMove _applyMove;
    public int MovesLimit => Config.MovesLimit;
    public int MovesUsed { get; private set; }
    public CampaignConfig Config { get; }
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
        Board = board;
        _applyMove = new ApplyMove(config, board);
        _elementSpawner = elementSpawner;
    }
    public bool RegisterMove(MoveDirection move)
    {
        if (MovesUsed >= MovesLimit)
        {
            throw new InvalidOperationException("Move limit reached");
        }
        bool moveApplied = _applyMove.MoveToDirection(move);
        if (moveApplied)
        {
            MovesUsed++;
            _elementSpawner.Spawn(Board);
        }
        return moveApplied;
    }
}
