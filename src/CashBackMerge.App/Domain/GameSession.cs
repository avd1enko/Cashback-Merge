namespace CashBackMerge.App.Domain;

public class GameSession
{
    // public Board board { get; }
    
    public int MovesLimit { get; }
    public int MovesUsed { get; private set; }

    public GameSession(int movesLimit)
    {
        if (movesLimit <= 0)
        {
            throw new ArgumentException("Moves limit must be above zero", nameof(movesLimit));
        }
        // проверить сумму вероятностей
        

        MovesLimit = movesLimit;
        MovesUsed = 0;
    }


}
