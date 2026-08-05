namespace SA.Automate.Brickset.Actions;

/// <summary>
/// Output produced by the Search Sets action.
/// </summary>
public sealed class SearchSetsOutput
{
    /// <summary>Gets the total number of sets matching the search, as reported by Brickset (may exceed the page size).</summary>
    public int MatchCount { get; init; }

    /// <summary>Gets the page of matching sets returned, summarised.</summary>
    public IReadOnlyList<BricksetSetSummary> Sets { get; init; } = [];

    /// <summary>Gets the full, unprocessed JSON response returned by the Brickset API.</summary>
    public string? RawResponse { get; init; }
}
