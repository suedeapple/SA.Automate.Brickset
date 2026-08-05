using System.Text.Json.Serialization;

namespace SA.Automate.Brickset.Models;

/// <summary>
/// Raw response shape returned by the Brickset API <c>getSets</c> method.
/// </summary>
internal class BricksetGetSetsResponse
{
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("matches")]
    public int Matches { get; set; }

    [JsonPropertyName("sets")]
    public List<BricksetSet>? Sets { get; set; }
}

internal class BricksetSet
{
    [JsonPropertyName("setID")]
    public int SetID { get; set; }

    [JsonPropertyName("number")]
    public string? Number { get; set; }

    [JsonPropertyName("numberVariant")]
    public int NumberVariant { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("year")]
    public int Year { get; set; }

    [JsonPropertyName("theme")]
    public string? Theme { get; set; }

    [JsonPropertyName("themeGroup")]
    public string? ThemeGroup { get; set; }

    [JsonPropertyName("subtheme")]
    public string? Subtheme { get; set; }

    [JsonPropertyName("category")]
    public string? Category { get; set; }

    [JsonPropertyName("released")]
    public bool Released { get; set; }

    [JsonPropertyName("pieces")]
    public int? Pieces { get; set; }

    [JsonPropertyName("minifigs")]
    public int? Minifigs { get; set; }

    [JsonPropertyName("image")]
    public BricksetImage? Image { get; set; }

    [JsonPropertyName("bricksetURL")]
    public string? BricksetURL { get; set; }

    [JsonPropertyName("collections")]
    public BricksetCollections? Collections { get; set; }

    [JsonPropertyName("LEGOCom")]
    public BricksetLegoCom? LEGOCom { get; set; }

    [JsonPropertyName("rating")]
    public double Rating { get; set; }

    [JsonPropertyName("reviewCount")]
    public int ReviewCount { get; set; }

    [JsonPropertyName("packagingType")]
    public string? PackagingType { get; set; }

    [JsonPropertyName("availability")]
    public string? Availability { get; set; }

    [JsonPropertyName("instructionsCount")]
    public int InstructionsCount { get; set; }

    [JsonPropertyName("additionalImageCount")]
    public int AdditionalImageCount { get; set; }

    [JsonPropertyName("ageRange")]
    public BricksetAgeRange? AgeRange { get; set; }

    [JsonPropertyName("dimensions")]
    public BricksetDimensions? Dimensions { get; set; }

    [JsonPropertyName("barcode")]
    public BricksetBarcode? Barcode { get; set; }

    [JsonPropertyName("extendedData")]
    public BricksetExtendedData? ExtendedData { get; set; }

    [JsonPropertyName("lastUpdated")]
    public string? LastUpdated { get; set; }
}

internal class BricksetImage
{
    [JsonPropertyName("thumbnailURL")]
    public string? ThumbnailURL { get; set; }

    [JsonPropertyName("imageURL")]
    public string? ImageURL { get; set; }
}

internal class BricksetCollections
{
    [JsonPropertyName("ownedBy")]
    public int OwnedBy { get; set; }

    [JsonPropertyName("wantedBy")]
    public int WantedBy { get; set; }
}

internal class BricksetLegoCom
{
    [JsonPropertyName("US")]
    public BricksetLegoComRegion? US { get; set; }

    [JsonPropertyName("UK")]
    public BricksetLegoComRegion? UK { get; set; }

    [JsonPropertyName("CA")]
    public BricksetLegoComRegion? CA { get; set; }

    [JsonPropertyName("DE")]
    public BricksetLegoComRegion? DE { get; set; }
}

internal class BricksetLegoComRegion
{
    [JsonPropertyName("retailPrice")]
    public decimal? RetailPrice { get; set; }

    [JsonPropertyName("dateFirstAvailable")]
    public string? DateFirstAvailable { get; set; }

    [JsonPropertyName("dateLastAvailable")]
    public string? DateLastAvailable { get; set; }
}

internal class BricksetAgeRange
{
    [JsonPropertyName("min")]
    public int? Min { get; set; }

    [JsonPropertyName("max")]
    public int? Max { get; set; }
}

internal class BricksetDimensions
{
    [JsonPropertyName("height")]
    public double? Height { get; set; }

    [JsonPropertyName("width")]
    public double? Width { get; set; }

    [JsonPropertyName("depth")]
    public double? Depth { get; set; }

    [JsonPropertyName("weight")]
    public double? Weight { get; set; }
}

internal class BricksetBarcode
{
    [JsonPropertyName("EAN")]
    public string? EAN { get; set; }

    [JsonPropertyName("UPC")]
    public string? UPC { get; set; }
}

internal class BricksetExtendedData
{
    [JsonPropertyName("notes")]
    public string? Notes { get; set; }

    [JsonPropertyName("tags")]
    public List<string>? Tags { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}

/// <summary>
/// Best-effort shape for a Brickset API error response, e.g. <c>{"status":"error","message":"..."}</c>.
/// </summary>
internal class BricksetErrorResponse
{
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }
}
