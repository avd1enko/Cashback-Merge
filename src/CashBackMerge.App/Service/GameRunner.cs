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
        var random = new Random(Seed);
        for (int i = 0; i < 2; i++)
        {
            (int, int) cords = CreateElement(board, random);
            int row = cords.Item1;
            int col = cords.Item2;
            board.SetElement(row, col, 1);
        }
        
        return new GameSession(board, config);
    }

    private (int, int) CreateElement(Board board, Random random)
    {
        var availablePositions = board.GetAvailablePositions();
        if (availablePositions.Count == 0)
        {
            throw new InvalidOperationException("Board is full at the moment");
        }
        var position = availablePositions[random.Next(availablePositions.Count)];
        return (position.Row, position.Column);
    }
}