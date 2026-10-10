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
    
    public bool MoveToDirection(MoveDirection move)
    {
        bool moveApplied = false;
        switch (move)
        {
            case MoveDirection.Left:
                moveApplied = Board.MoveHorizontal(MoveDirection.Left);
                break;
            case MoveDirection.Right:
                moveApplied = Board.MoveHorizontal(MoveDirection.Right);
                break;
            case MoveDirection.Up:
                moveApplied = Board.MoveVertical(MoveDirection.Up);
                break;
            case MoveDirection.Down:
                moveApplied = Board.MoveVertical(MoveDirection.Down);
                break;
        }
        return moveApplied;
    }
}