using Oms.Domain.Interfaces;

namespace Oms.Infrastructure.Graph;

/// <summary>
/// In-memory graph service using an adjacency list representation.
///
/// Data structure:
///   The graph is stored as a Dictionary where each key is a node ID and its value
///   is a list of (NodeId, Weight) tuples representing edges to neighbouring nodes.
///   Edges are bidirectional — calling AddEdge(A, B, w) creates links in both directions.
/// </summary>
public sealed class InMemoryGraphService : IGraphService
{
    private readonly Dictionary<Guid, List<(Guid NodeId, double Weight)>> _adjacencyList = new();

    /// <summary>
    /// Adds a bidirectional (undirected) edge between two nodes with the given weight.
    /// Both nodes are created implicitly if they do not already exist.
    /// </summary>
    public void AddEdge(Guid from, Guid to, double weight = 1.0)
    {
        if (!_adjacencyList.ContainsKey(from))
            _adjacencyList[from] = [];

        if (!_adjacencyList.ContainsKey(to))
            _adjacencyList[to] = [];

        _adjacencyList[from].Add((to, weight));
        _adjacencyList[to].Add((from, weight));
    }

    /// <summary>
    /// Returns the IDs of all nodes directly connected to the given node.
    /// </summary>
    public IReadOnlyList<Guid> GetNeighbours(Guid nodeId)
    {
        if (!_adjacencyList.TryGetValue(nodeId, out var neighbours))
            return [];

        return neighbours.Select(n => n.NodeId).ToList().AsReadOnly();
    }

    /// <summary>
    /// Returns the IDs and edge weights of all nodes directly connected to the given node.
    /// </summary>
    public IReadOnlyList<(Guid NodeId, double Weight)> GetWeightedNeighbours(Guid nodeId)
    {
        if (!_adjacencyList.TryGetValue(nodeId, out var neighbours))
            return [];

        return neighbours.AsReadOnly();
    }

    /// <summary>
    /// Clears all nodes and edges from the graph.
    /// </summary>
    public void Clear()
    {
        _adjacencyList.Clear();
    }
}
