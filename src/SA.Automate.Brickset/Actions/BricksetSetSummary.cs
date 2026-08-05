namespace SA.Automate.Brickset.Actions;

/// <summary>
/// A lightweight summary of a matching set, as returned by the Search Sets action.
/// </summary>
public sealed class BricksetSetSummary
{
    /// <summary>Gets the set number including variant suffix, e.g. "71043-1".</summary>
    public string? SetNumber { get; init; }

    /// <summary>Gets the set's name, e.g. "Millennium Falcon".</summary>
    public string? Name { get; init; }

    /// <summary>Gets the year the set was released.</summary>
    public int Year { get; init; }

    /// <summary>Gets the theme, e.g. "Star Wars".</summary>
    public string? Theme { get; init; }

    /// <summary>Gets the subtheme, e.g. "Ultimate Collector Series".</summary>
    public string? Subtheme { get; init; }

    /// <summary>Gets the number of pieces in the set.</summary>
    public int Pieces { get; init; }

    /// <summary>Gets the number of minifigs included in the set.</summary>
    public int Minifigs { get; init; }

    /// <summary>Gets the URL of the thumbnail set image.</summary>
    public string? ThumbnailUrl { get; init; }

    /// <summary>Gets the URL of the set's page on Brickset.</summary>
    public string? BricksetUrl { get; init; }

    /// <summary>Gets the average user rating for the set.</summary>
    public double Rating { get; init; }

    /// <summary>Gets the US retail price in USD, as reported by LEGO.com.</summary>
    public decimal? RetailPriceUs { get; init; }

    /// <summary>Gets the UK retail price in GBP, as reported by LEGO.com.</summary>
    public decimal? RetailPriceUk { get; init; }

    /// <summary>Gets the Canadian retail price in CAD, as reported by LEGO.com.</summary>
    public decimal? RetailPriceCa { get; init; }

    /// <summary>Gets the German retail price in EUR, as reported by LEGO.com.</summary>
    public decimal? RetailPriceDe { get; init; }
}
