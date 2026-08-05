using Umbraco.Automate.Core.Settings;

namespace SA.Automate.Brickset.Actions;

/// <summary>
/// Defines the configurable settings for the Search Sets action in Umbraco Automate.
/// </summary>
public class SearchSetsSettings
{
    /// <summary>Optional free-text search, e.g. a set name.</summary>
    [Field(
        Label = "Query",
        Description = "Optional. Free-text search, e.g. a set name. Supports bindings. At least one of Query, Theme, or Year is required.",
        SupportsBindings = true,
        SortOrder = 1)]
    public string? Query { get; set; }

    /// <summary>Optional theme filter, e.g. "Star Wars".</summary>
    [Field(
        Label = "Theme",
        Description = "Optional. Filters by theme, e.g. \"Star Wars\". Supports bindings. At least one of Query, Theme, or Year is required.",
        SupportsBindings = true,
        SortOrder = 2)]
    public string? Theme { get; set; }

    /// <summary>Optional release year filter.</summary>
    [Field(
        Label = "Year",
        Description = "Optional. Filters by release year, e.g. 2023. Supports bindings. At least one of Query, Theme, or Year is required.",
        SupportsBindings = true,
        SortOrder = 3)]
    public int? Year { get; set; }

    /// <summary>Maximum number of results to return. Defaults to 20.</summary>
    [Field(
        Label = "Page Size",
        Description = "Optional. The maximum number of results to return. Defaults to 20. Supports bindings.",
        SupportsBindings = true,
        SortOrder = 4)]
    public int? PageSize { get; set; }
}
