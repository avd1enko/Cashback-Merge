using CashBackMerge.App.Configuration;
using CashBackMerge.App.Domain;
using CashBackMerge.App.Service;

namespace CashBackMerge.Tests.Mandatory.Mr1;

/// <summary>Обязательные тесты: воспроизводимость по seed.</summary>
public class SeedTest
{
    [Fact(DisplayName = "Одинаковый конфиг и seed дают одинаковое начальное поле")]
    public void SameConfigAndSeedProduceSameInitialBoard()
    {
        var spawnRules = new List<SpawnRule> { new(1, 0.85m), new(2, 0.15m)};
        var config = new CampaignConfig(20, spawnRules);
        
        var firstGame = new GameRunner(8).StartGame(config);
        var secondGame = new GameRunner(8).StartGame(config);
        
        for (int row = 0; row < Board.SizeOfMatrix; row++)
        {
            for (int col = 0; col < Board.SizeOfMatrix; col++)
            {
                Assert.Equal(
                    firstGame.Board.GetElement(row, col),
                    secondGame.Board.GetElement(row, col));
            }
        }
    }

    [Fact(DisplayName = "Одинаковый конфиг, seed и стратегия дают одинаковый отчёт симуляции",
          Skip = "MR3: реализуй тест и удали эту строку")]
    public void SameInputsProduceSameSimulationReport()
    {
        Assert.Fail("Тест не реализован");
    }
}