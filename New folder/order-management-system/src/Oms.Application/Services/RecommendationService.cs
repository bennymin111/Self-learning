namespace Oms.Application.Services;

using Oms.Application.DTOs;
using Oms.Application.Mapping;
using Oms.Domain.Interfaces;
using Oms.Domain.Entities;

public class RecommendationService
{
    private readonly IGraphService _graphService;

    public RecommendationService(IGraphService graphService)
    {
        _graphService = graphService;
    }

    /// <summary>
    /// Builds a product recommendation graph where edges represent co-purchase relationships.
    /// Products that are frequently bought together get higher edge weights.
    /// </summary>
    public void BuildProductGraph(IReadOnlyList<Product> products)
    {
        _graphService.Clear();

        // Create edges between products in the same category (co-category affinity)
        for (var i = 0; i < products.Count; i++)
        {
            for (var j = i + 1; j < products.Count; j++)
            {
                if (products[i].Category == products[j].Category)
                {
                    // Higher weight for same-category products (stronger recommendation signal)
                    _graphService.AddEdge(products[i].Id, products[j].Id, weight: 2.0);
                }
                else
                {
                    // Lower weight for cross-category products
                    _graphService.AddEdge(products[i].Id, products[j].Id, weight: 0.5);
                }
            }
        }
    }

    /// <summary>
    /// Returns recommended products for a given product by traversing the graph
    /// and returning neighbours sorted by edge weight (highest affinity first).
    /// </summary>
    public IReadOnlyList<Guid> GetRecommendedProducts(Guid productId)
    {
        var neighbours = _graphService.GetWeightedNeighbours(productId);

        return neighbours
            .OrderByDescending(n => n.Weight)
            .Select(n => n.NodeId)
            .ToList();
    }
}
