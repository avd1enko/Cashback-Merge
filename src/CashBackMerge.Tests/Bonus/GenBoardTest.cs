using CashBackMerge.App.Domain;
using CashBackMerge.App.Configuration;
using CashBackMerge.App.Configuration.DTO;
using CashBackMerge.App.Simulation;
using CashBackMerge.App.Simulation.Strategies;

namespace CashBackMerge.Tests.Bonus;

public class GenBoardTest
{

    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    public void SumStaysSame(int size)
    {
        var random = new Random(38);
        int[] values = { 0, 1, 2, 4, 8, 16 };

        for (int attempt = 0; attempt < 100; attempt++)
        {
            var board = new Board(size);
            for (int row = 0; row < board.SizeOfMatrix; row++)
            {
                for (int col = 0; col < board.SizeOfMatrix; col++)
                {
                    int index = random.Next(values.Length);
                    int value = values[index];
                    if (value > 0)
                    {
                        board.SetElement(row, col, value);
                    }
                }
            }

            var sumBefore = GetSum(board);

            foreach (var direction in Enum.GetValues<MoveDirection>())
            {
                var copy = board.Clone();
                switch (direction)
                {
                    case MoveDirection.Left:
                        copy.MoveHorizontal(direction);
                        break;
                    case MoveDirection.Right:
                        copy.MoveHorizontal(direction);
                        break;

                    case MoveDirection.Up:
                        copy.MoveVertical(direction);
                        break;
                    case MoveDirection.Down:
                        copy.MoveVertical(direction);
                        break;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(direction));
                }

                var sumAfter = GetSum(copy);
                Assert.Equal(sumBefore, sumAfter);
            }
        }
    }

    private static int GetSum(Board board)
    {
        int sum = 0;
        for (int row = 0; row < board.SizeOfMatrix; row++)
        {
            for (int col = 0; col < board.SizeOfMatrix; col++)
            {
                var value = board.GetElement(row, col);

                if (value != null)
                {
                    sum += value.Value;
                }
            }
        }
        return sum;
    }
    
    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    public void ElementsDoNotMergeTwice(int size)
    {
        var random = new Random(38);
        int[] values = { 1, 2, 4, 8, 16 };

        for (int i = 0; i < 100; i++)
        {
            var board = new Board(size);

            int index = random.Next(values.Length);
            int value = values[index];
            int row = random.Next(size);

            board.SetElement(row, 0, value);
            board.SetElement(row, 1, value);
            board.SetElement(row, 2, value * 2);

            board.MoveHorizontal(MoveDirection.Left);

            Assert.Equal(value * 2, board.GetElement(row, 0));
            Assert.Equal(value * 2, board.GetElement(row, 1));
        }
    }
    
    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    public void SameSeedGivesEqualResult(int size)
    {
        var spawnRules = new List<SpawnRule>
        {
            new(1, 0.85m),
            new(2, 0.15m)
        };

        var rewardRules = new List<RewardRule>
        {
            new(1, 1),
            new(2, 2),
            new(4, 4),
            new(8, 8),
            new(16, 16),
            new(32, 32)
        };
        var config = new CampaignConfig(20, spawnRules, rewardRules, 32, 0.20m, size);
        var random = new Random(38);
        for (int i = 0; i < 20; i++)
        {
            int seed = random.Next();
            var firstStrategy = new RandomStrategy(new Random(seed));
            var firstSimulation = new BatchSimulation(firstStrategy, config, seed);
            var firstResults = firstSimulation.RunSimulation(50);
            
            var secondStrategy = new RandomStrategy(new Random(seed));
            var secondSimulation = new BatchSimulation(secondStrategy, config, seed);
            var secondResults = secondSimulation.RunSimulation(50);

            Assert.Equal(firstResults, secondResults);
        }
    }
}