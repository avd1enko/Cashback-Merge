using CashBackMerge.App.Configuration;
using CashBackMerge.App.Configuration.DTO;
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
    public int? MaxElement { get; private set; }
    public int Reward { get; private set; }
    public int InterReward => GetReward(_board.GetMaxElement());
    public bool IsFinished => MovesUsed >= MovesLimit || !_board.HasAvailableMoves();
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
            if (IsFinished)
            {
                int maxElement = _board.GetMaxElement();
                MaxElement = maxElement;
                Reward = GetReward(maxElement);
            }
        }
        return moveApplied;
    }

    private int GetReward(int MaxElement)
    {
        RewardRule maxRule = Config.RewardRules.MaxBy(x => x.MaxValue)!;
        if (MaxElement >= maxRule.MaxValue)
        {
            return maxRule.Cashback;
        }
        foreach (var rule in Config.RewardRules)
        {
            if (rule.MaxValue == MaxElement)
            {
                return rule.Cashback;
            }
        }
        throw new InvalidOperationException("No reward for this value");
    }
}
