using CashBackMerge.App.Domain;

namespace CashBackMerge.App.Simulation.Strategies;

public interface IMoveStrategy
{
    MoveDirection GetMove(IReadOnlyBoard board);
    String Name { get; }
}