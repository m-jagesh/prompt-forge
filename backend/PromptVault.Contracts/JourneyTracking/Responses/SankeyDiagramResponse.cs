namespace PromptVault.Contracts.JourneyTracking.Responses;

/// <summary>
/// Sankey diagram node
/// </summary>
public record SankeyNode
{
    /// <summary>
    /// Node name (page path)
    /// </summary>
    public string Name { get; init; } = string.Empty;
}

/// <summary>
/// Sankey diagram link between nodes
/// </summary>
public record SankeyLink
{
    /// <summary>
    /// Source node index
    /// </summary>
    public int Source { get; init; }

    /// <summary>
    /// Target node index
    /// </summary>
    public int Target { get; init; }

    /// <summary>
    /// Flow value (number of sessions)
    /// </summary>
    public int Value { get; init; }
}

/// <summary>
/// Sankey diagram data for visualization
/// </summary>
public record SankeyDiagramResponse
{
    /// <summary>
    /// List of unique nodes
    /// </summary>
    public List<SankeyNode> Nodes { get; init; } = new();

    /// <summary>
    /// List of links between nodes
    /// </summary>
    public List<SankeyLink> Links { get; init; } = new();

    /// <summary>
    /// Date range
    /// </summary>
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
}
