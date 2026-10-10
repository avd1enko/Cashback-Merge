using CashBackMerge.App.Configuration;
using CashBackMerge.App.Domain;

namespace CashBackMerge.App.GameLogic;

public class ApplyMove
{
    public Board Board { get; }
    public CampaignConfig Config { get; }

    public ApplyMove(CampaignConfig config, Board board)
    {
        Config = config;
        Board = board;
    }
    
    public (bool, int) MoveToDirection(MoveDirection move)
    {
        bool moveApplied = false;
        int score = 0;
        switch (move)
        {
            case MoveDirection.Left:
                (moveApplied, score) = Board.MoveHorizontal(MoveDirection.Left);
                break;
            case MoveDirection.Right:
                (moveApplied, score) = Board.MoveHorizontal(MoveDirection.Right);
                break;
            case MoveDirection.Up:
                (moveApplied, score) = Board.MoveVertical(MoveDirection.Up);
                break;
            case MoveDirection.Down:
                (moveApplied, score) = Board.MoveVertical(MoveDirection.Down);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(move));
        }
        return (moveApplied, score);
    }
}