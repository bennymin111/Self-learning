namespace Oms.Domain.Interfaces;

public interface IGraphService
{
    void AddEdge(Guid from, Guid to, double weight = 1.0);
    IReadOnlyList<Guid> GetNeighbours(Guid nodeId);
    IReadOnlyList<(Guid NodeId, double Weight)> GetWeightedNeighbours(Guid nodeId);
    void Clear();
}
