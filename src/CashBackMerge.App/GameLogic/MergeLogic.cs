using CashBackMerge.App.Domain;
namespace CashBackMerge.App.GameLogic;

public static class MergeLogic
{
    public static (List<int?> rowList, int score) MergeToStart(List<int?> rowList, int sizeOfMatrix)
    {
        int score = 0;
        for (int i = 0; i < rowList.Count-1; i++)
        {
            if (rowList[i] == rowList[i + 1])
            {
                rowList[i] += rowList[i + 1];
                score += rowList[i].Value;
                rowList.RemoveAt(i+1);
            }
        }
        while (rowList.Count < sizeOfMatrix)
        {
            rowList.Add(null);
        }
        return (rowList, score);
    }
    
    public static (List<int?> rowList, int score) MergeToEnd(List<int?> rowList, int sizeOfMatrix)
    {
        int score = 0;
        for (int i = rowList.Count-1; i > 0; i--)
        {
            if (rowList[i - 1] == rowList[i])
            {
                rowList[i] += rowList[i - 1];
                score += rowList[i].Value;
                rowList.RemoveAt(i - 1);
                i--;
            }
        }
        while (rowList.Count < sizeOfMatrix)
        {
            rowList.Insert(0, null);
        }
        return (rowList, score);
    }
    
}