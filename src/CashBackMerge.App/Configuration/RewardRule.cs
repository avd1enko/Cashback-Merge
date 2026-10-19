namespace CashBackMerge.App.Configuration.DTO;

public class RewardRule
{
    public int MaxValue { get; }
    public int Cashback { get; }

    public RewardRule(int maxValue, int cashback)
    {
        MaxValue = maxValue;
        Cashback = cashback;
    }
}