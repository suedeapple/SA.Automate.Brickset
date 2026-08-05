namespace SA.Automate.Brickset.Actions;

/// <summary>
/// Output produced by the Get Set By Number action.
/// </summary>
public sealed class GetSetByNumberOutput
{
    /// <summary>Gets Brickset's internal numeric ID for the set.</summary>
    public int SetId { get; init; }

    /// <summary>Gets the set's name, e.g. "Millennium Falcon".</summary>
    public string? Name { get; init; }

    /// <summary>Gets the resolved set number including variant suffix, e.g. "71043-1".</summary>
    public string? SetNumber { get; init; }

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

    /// <summary>Gets the URL of the full-size set image.</summary>
    public string? ImageUrl { get; init; }

    /// <summary>Gets the URL of the thumbnail set image.</summary>
    public string? ThumbnailUrl { get; init; }

    /// <summary>Gets the URL of the set's page on Brickset.</summary>
    public string? BricksetUrl { get; init; }

    /// <summary>Gets the average user rating for the set.</summary>
    public double Rating { get; init; }

    /// <summary>Gets the number of user reviews for the set.</summary>
    public int ReviewCount { get; init; }

    /// <summary>Gets the packaging type, e.g. "Box".</summary>
    public string? PackagingType { get; init; }

    /// <summary>Gets the set's availability, e.g. "Retail".</summary>
    public string? Availability { get; init; }

    /// <summary>Gets the number of instructions available for the set.</summary>
    public int InstructionsCount { get; init; }

    /// <summary>Gets the minimum recommended age for the set.</summary>
    public int? AgeMin { get; init; }

    /// <summary>Gets the maximum recommended age for the set.</summary>
    public int? AgeMax { get; init; }

    /// <summary>Gets the packaging height in centimetres.</summary>
    public double? DimensionsHeight { get; init; }

    /// <summary>Gets the packaging width in centimetres.</summary>
    public double? DimensionsWidth { get; init; }

    /// <summary>Gets the packaging depth in centimetres.</summary>
    public double? DimensionsDepth { get; init; }

    /// <summary>Gets the packaging weight in grams.</summary>
    public double? DimensionsWeight { get; init; }

    /// <summary>Gets the set's EAN barcode.</summary>
    public string? Ean { get; init; }

    /// <summary>Gets the set's UPC barcode.</summary>
    public string? Upc { get; init; }

    /// <summary>Gets the US retail price in USD, as reported by LEGO.com.</summary>
    public decimal? RetailPriceUs { get; init; }

    /// <summary>Gets the UK retail price in GBP, as reported by LEGO.com.</summary>
    public decimal? RetailPriceUk { get; init; }

    /// <summary>Gets the Canadian retail price in CAD, as reported by LEGO.com.</summary>
    public decimal? RetailPriceCa { get; init; }

    /// <summary>Gets the German retail price in EUR, as reported by LEGO.com.</summary>
    public decimal? RetailPriceDe { get; init; }

    /// <summary>Gets when Brickset's data for this set was last updated.</summary>
    public string? LastUpdated { get; init; }

    /// <summary>Gets the full, unprocessed JSON response returned by the Brickset API.</summary>
    public string? RawResponse { get; init; }
}
