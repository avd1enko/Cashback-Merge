using CashBackMerge.App.Configuration;

namespace CashBackMerge.App.Domain;

public class  GameSession
{
    public Board Board { get; }
    public int MovesLimit => Config.MovesLimit;
    public int MovesUsed { get; private set; }
    public CampaignConfig Config { get;}
    public int Seed { get; }


    public GameSession(Board board, CampaignConfig config, int? seed = null)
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
    }
}
