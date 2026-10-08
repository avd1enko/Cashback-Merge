using CashBackMerge.App.Domain;
using CashBackMerge.App.Configuration;
namespace CashBackMerge.App.Service;

public class GameRunner
{
    public int Seed { get; }

    public GameRunner(int? seed = null)
    {
        Seed = seed ?? Random.Shared.Next();
    }

    public GameSession StartGame(CampaignConfig config)
    {
        var board = new Board();

        return new GameSession(board, config, Seed);
    }
}