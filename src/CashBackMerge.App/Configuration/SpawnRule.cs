namespace CashBackMerge.App.Configuration;

public class SpawnRule
{
    public int Cashback { get; }
    public decimal Probability { get; }

    public SpawnRule(int cashback, decimal probability)
    {
        if (probability <= 0 || probability > 1)
        {
            throw new ArgumentException("Probability must be between 0 and 1", nameof(probability));
        }
        if (cashback <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cashback));
        }
        Cashback = cashback;
        Probability = probability;
    }
}