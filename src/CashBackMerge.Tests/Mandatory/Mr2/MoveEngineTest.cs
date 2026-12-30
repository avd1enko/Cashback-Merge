using CashBackMerge.App.Configuration;
using CashBackMerge.App.Configuration.DTO;
using CashBackMerge.App.Domain;
using CashBackMerge.App.GameLogic;

namespace CashBackMerge.Tests.Mandatory.Mr2;

/// <summary>Обязательные тесты: движок ходов — что считается ходом и что после него происходит.</summary>
public class MoveEngineTest
{
    [Fact(DisplayName = "Невалидный ход не меняет поле, не тратит ход и не создаёт плитку")]
    public void InvalidMoveChangesNothing()
    {
        var board = new Board();
        board.SetElement(0, 0, 1);
        var rewardRules = new List<RewardRule>
        {
            new(1, 1),
            new(2, 2),
            new(4, 4),
            new(8, 8),
            new(16, 16),
            new(32, 32)
        };
        var config = new CampaignConfig(
            10,
            new List<SpawnRule> { new SpawnRule(1, 1m) }, rewardRules, 32, 0.20m, 4);

        var elementSpawner = new ElementSpawner(new Random(1), config.SpawnRules);
        var session = new GameSession(board, config, elementSpawner);

        bool moveApplied = session.RegisterMove(MoveDirection.Left);
        Assert.False(moveApplied);
        Assert.Equal(0, session.MovesUsed);

        Assert.Equal(1, board.GetElement(0, 0));
        for (int row = 0; row < board.SizeOfMatrix; row++)
        {
            for (int col = 0; col < board.SizeOfMatrix; col++)
            {
                if (row == 0 && col == 0)
                {
                    continue;
                }

                Assert.Null(board.GetElement(row, col));
            }
        }
    }

    [Fact(DisplayName = "После валидного хода появляется ровно одна новая плитка")]
    public void ValidMoveSpawnsExactlyOneTile()
    {
        var board = new Board();
        board.SetElement(0, 1, 1);
        var rewardRules = new List<RewardRule>
        {
            new(1, 1),
            new(2, 2),
            new(4, 4),
            new(8, 8),
            new(16, 16),
            new(32, 32)
        };

        var config = new CampaignConfig(10, new List<SpawnRule> { new SpawnRule(1, 1m) }, rewardRules, 32, 0.20m, 4);
        var elementSpawner = new ElementSpawner(new Random(1), config.SpawnRules);
        var session = new GameSession(board, config, elementSpawner);
        bool moveApplied = session.RegisterMove(MoveDirection.Left);

        Assert.True(moveApplied);
        Assert.Equal(board.SizeOfMatrix * board.SizeOfMatrix - 2, board.GetAvailablePositions().Count);

    }

    [Fact(DisplayName = "После N валидных ходов игра завершена")]
    public void GameEndsAfterMovesLimit()
    {
        var board = new Board();
        board.SetElement(0, 1, 1);
        var rewardRules = new List<RewardRule>
        {
            new(1, 1),
            new(2, 2),
            new(4, 4),
            new(8, 8),
            new(16, 16),
            new(32, 32)
        };
        var config = new CampaignConfig(
            1, new List<SpawnRule> { new SpawnRule(1, 1m) }, rewardRules, 32, 0.20m, 4);
        var elementSpawner = new ElementSpawner(new Random(1), config.SpawnRules);
        var session = new GameSession(board, config, elementSpawner);
        bool moveApplied = session.RegisterMove(MoveDirection.Left);
        Assert.True(moveApplied);
        Assert.Equal(1, session.MovesUsed);
        Assert.True(session.IsFinished);
    }

    [Fact(DisplayName = "Достижение плитки 32% не заканчивает игру — доигрываем до лимита ходов")]
    public void ReachingMaxTileDoesNotEndGame()
    {
        var board = new Board();
        board.SetElement(0, 0, 16);
        board.SetElement(0, 1, 16);
        var rewardRules = new List<RewardRule>
        {
            new(1, 1),
            new(2, 2),
            new(4, 4),
            new(8, 8),
            new(16, 16),
            new(32, 32)
        };
        var config = new CampaignConfig(
            3, new List<SpawnRule> { new SpawnRule(1, 1m) }, rewardRules, 32, 0.20m, 4);
        var elementSpawner = new ElementSpawner(new Random(1), config.SpawnRules);
        var session = new GameSession(board, config, elementSpawner);

        bool moveApplied = session.RegisterMove(MoveDirection.Left);

        Assert.True(moveApplied);
        Assert.Equal(32, board.GetElement(0, 0));
        Assert.Equal(1, session.MovesUsed);
        Assert.False(session.IsFinished);
    }

    [Fact(DisplayName = "Score считается по правилам и растёт только при слияниях")]
    public void ScoreIsCalculatedOnMerges()
    {
        var rewardRules = new List<RewardRule>
        {
            new(1, 1),
            new(2, 2),
            new(4, 4),
            new(8, 8),
            new(16, 16),
            new(32, 32)
        };
        var config = new CampaignConfig(
            3, new List<SpawnRule> { new SpawnRule(1, 1m) }, rewardRules, 32, 0.20m, 4);

        var board = new Board();
        board.SetElement(0, 0, 1);
        board.SetElement(0, 1, 1);

        var mergeSession = new GameSession(
            board,
            config,
            new ElementSpawner(new Random(1), config.SpawnRules));

        mergeSession.RegisterMove(MoveDirection.Left);

        Assert.Equal(2, mergeSession.Score);


        var boardIn = new Board();
        boardIn.SetElement(0, 1, 1);

        var shiftSession = new GameSession(
            boardIn,
            config,
            new ElementSpawner(new Random(1), config.SpawnRules));

        shiftSession.RegisterMove(MoveDirection.Left);
        Assert.Equal(0, shiftSession.Score);
    }
}