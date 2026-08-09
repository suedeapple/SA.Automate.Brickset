using Umbraco.Automate.Core.Settings;

namespace SA.Automate.Brickset.Actions;

/// <summary>
/// Defines the configurable settings for the Save Set To Content action in Umbraco Automate.
/// Every field below (other than <see cref="ContentKey"/>, <see cref="Culture"/>,
/// <see cref="Segment"/>, and <see cref="NodeName"/>) is optional and mirrors a property of
/// <see cref="GetSetByNumberOutput"/>, plus a free-text <see cref="ProductDescription"/>. Only
/// fields with a supplied value are written to the content item, onto the hardcoded property
/// alias noted against each field below (see the matching <c>PropertyAlias*</c> constants in
/// <see cref="SaveSetToContentAction"/>) — a field is silently skipped if the node's content
/// type doesn't have that property, so you only need to add the properties for the fields you
/// actually use.
/// </summary>
public class SaveSetToContentSettings
{
    /// <summary>The key (GUID) of the content item to update. Required.</summary>
    [Field(
        Label = "Content Key",
        Description = "The key of the content item to update.",
        SupportsBindings = true,
        SortOrder = 0)]
    public string ContentKey { get; set; } = string.Empty;

    /// <summary>Optional. When supplied, renames the content item itself (its node name), separate from the "bricksetName" property (see <see cref="Name"/>).</summary>
    [Field(
        Label = "Node Name",
        Description = "Optional. When supplied, renames the content item itself (its node name in the Umbraco tree). Independent of the Name field below, which writes to property alias \"bricksetName\" instead.",
        SupportsBindings = true,
        SortOrder = 1)]
    public string? NodeName { get; set; }

    /// <summary>Brickset's internal numeric ID for the set. Writes to property alias "bricksetSetId".</summary>
    [Field(
        Label = "Set Id",
        Description = "Writes to property alias \"bricksetSetId\".",
        SupportsBindings = true,
        SortOrder = 10)]
    public string? SetId { get; set; }

    /// <summary>The set's name, e.g. "Millennium Falcon". Writes to property alias "bricksetName".</summary>
    [Field(
        Label = "Name",
        Description = "Writes to property alias \"bricksetName\".",
        SupportsBindings = true,
        SortOrder = 11)]
    public string? Name { get; set; }

    /// <summary>The resolved set number including variant suffix, e.g. "71043-1". Writes to property alias "bricksetSetNumber".</summary>
    [Field(
        Label = "Set Number",
        Description = "Writes to property alias \"bricksetSetNumber\".",
        SupportsBindings = true,
        SortOrder = 12)]
    public string? SetNumber { get; set; }

    /// <summary>The year the set was released. Writes to property alias "bricksetYear".</summary>
    [Field(
        Label = "Year",
        Description = "Writes to property alias \"bricksetYear\".",
        SupportsBindings = true,
        SortOrder = 13)]
    public string? Year { get; set; }

    /// <summary>The theme, e.g. "Star Wars". Writes to property alias "bricksetTheme".</summary>
    [Field(
        Label = "Theme",
        Description = "Writes to property alias \"bricksetTheme\".",
        SupportsBindings = true,
        SortOrder = 14)]
    public string? Theme { get; set; }

    /// <summary>The subtheme, e.g. "Ultimate Collector Series". Writes to property alias "bricksetSubtheme".</summary>
    [Field(
        Label = "Subtheme",
        Description = "Writes to property alias \"bricksetSubtheme\".",
        SupportsBindings = true,
        SortOrder = 15)]
    public string? Subtheme { get; set; }

    /// <summary>The number of pieces in the set. Writes to property alias "bricksetPieces".</summary>
    [Field(
        Label = "Pieces",
        Description = "Writes to property alias \"bricksetPieces\".",
        SupportsBindings = true,
        SortOrder = 16)]
    public string? Pieces { get; set; }

    /// <summary>The number of minifigs included in the set. Writes to property alias "bricksetMinifigs".</summary>
    [Field(
        Label = "Minifigs",
        Description = "Writes to property alias \"bricksetMinifigs\".",
        SupportsBindings = true,
        SortOrder = 17)]
    public string? Minifigs { get; set; }

    /// <summary>The URL of the full-size set image. Writes to property alias "bricksetImageUrl".</summary>
    [Field(
        Label = "Image Url",
        Description = "Writes to property alias \"bricksetImageUrl\".",
        SupportsBindings = true,
        SortOrder = 18)]
    public string? ImageUrl { get; set; }

    /// <summary>The URL of the thumbnail set image. Writes to property alias "bricksetThumbnailUrl".</summary>
    [Field(
        Label = "Thumbnail Url",
        Description = "Writes to property alias \"bricksetThumbnailUrl\".",
        SupportsBindings = true,
        SortOrder = 19)]
    public string? ThumbnailUrl { get; set; }

    /// <summary>The URL of the set's page on Brickset. Writes to property alias "bricksetUrl".</summary>
    [Field(
        Label = "Brickset Url",
        Description = "Writes to property alias \"bricksetUrl\".",
        SupportsBindings = true,
        SortOrder = 20)]
    public string? BricksetUrl { get; set; }

    /// <summary>The average user rating for the set. Writes to property alias "bricksetRating".</summary>
    [Field(
        Label = "Rating",
        Description = "Writes to property alias \"bricksetRating\".",
        SupportsBindings = true,
        SortOrder = 21)]
    public string? Rating { get; set; }

    /// <summary>The number of user reviews for the set. Writes to property alias "bricksetReviewCount".</summary>
    [Field(
        Label = "Review Count",
        Description = "Writes to property alias \"bricksetReviewCount\".",
        SupportsBindings = true,
        SortOrder = 22)]
    public string? ReviewCount { get; set; }

    /// <summary>The packaging type, e.g. "Box". Writes to property alias "bricksetPackagingType".</summary>
    [Field(
        Label = "Packaging Type",
        Description = "Writes to property alias \"bricksetPackagingType\".",
        SupportsBindings = true,
        SortOrder = 23)]
    public string? PackagingType { get; set; }

    /// <summary>The set's availability, e.g. "Retail". Writes to property alias "bricksetAvailability".</summary>
    [Field(
        Label = "Availability",
        Description = "Writes to property alias \"bricksetAvailability\".",
        SupportsBindings = true,
        SortOrder = 24)]
    public string? Availability { get; set; }

    /// <summary>The number of instructions available for the set. Writes to property alias "bricksetInstructionsCount".</summary>
    [Field(
        Label = "Instructions Count",
        Description = "Writes to property alias \"bricksetInstructionsCount\".",
        SupportsBindings = true,
        SortOrder = 25)]
    public string? InstructionsCount { get; set; }

    /// <summary>The minimum recommended age for the set. Writes to property alias "bricksetAgeMin".</summary>
    [Field(
        Label = "Age Min",
        Description = "Writes to property alias \"bricksetAgeMin\".",
        SupportsBindings = true,
        SortOrder = 26)]
    public string? AgeMin { get; set; }

    /// <summary>The maximum recommended age for the set. Writes to property alias "bricksetAgeMax".</summary>
    [Field(
        Label = "Age Max",
        Description = "Writes to property alias \"bricksetAgeMax\".",
        SupportsBindings = true,
        SortOrder = 27)]
    public string? AgeMax { get; set; }

    /// <summary>The packaging height in centimetres. Writes to property alias "bricksetDimensionsHeight".</summary>
    [Field(
        Label = "Dimensions Height",
        Description = "Writes to property alias \"bricksetDimensionsHeight\".",
        SupportsBindings = true,
        SortOrder = 28)]
    public string? DimensionsHeight { get; set; }

    /// <summary>The packaging width in centimetres. Writes to property alias "bricksetDimensionsWidth".</summary>
    [Field(
        Label = "Dimensions Width",
        Description = "Writes to property alias \"bricksetDimensionsWidth\".",
        SupportsBindings = true,
        SortOrder = 29)]
    public string? DimensionsWidth { get; set; }

    /// <summary>The packaging depth in centimetres. Writes to property alias "bricksetDimensionsDepth".</summary>
    [Field(
        Label = "Dimensions Depth",
        Description = "Writes to property alias \"bricksetDimensionsDepth\".",
        SupportsBindings = true,
        SortOrder = 30)]
    public string? DimensionsDepth { get; set; }

    /// <summary>The packaging weight in grams. Writes to property alias "bricksetDimensionsWeight".</summary>
    [Field(
        Label = "Dimensions Weight",
        Description = "Writes to property alias \"bricksetDimensionsWeight\".",
        SupportsBindings = true,
        SortOrder = 31)]
    public string? DimensionsWeight { get; set; }

    /// <summary>The set's EAN barcode. Writes to property alias "bricksetEan".</summary>
    [Field(
        Label = "Ean",
        Description = "Writes to property alias \"bricksetEan\".",
        SupportsBindings = true,
        SortOrder = 32)]
    public string? Ean { get; set; }

    /// <summary>The set's UPC barcode. Writes to property alias "bricksetUpc".</summary>
    [Field(
        Label = "Upc",
        Description = "Writes to property alias \"bricksetUpc\".",
        SupportsBindings = true,
        SortOrder = 33)]
    public string? Upc { get; set; }

    /// <summary>The US retail price in USD, as reported by LEGO.com. Writes to property alias "bricksetRetailPriceUs".</summary>
    [Field(
        Label = "Retail Price (US)",
        Description = "Writes to property alias \"bricksetRetailPriceUs\".",
        SupportsBindings = true,
        SortOrder = 34)]
    public string? RetailPriceUs { get; set; }

    /// <summary>The UK retail price in GBP, as reported by LEGO.com. Writes to property alias "bricksetRetailPriceUk".</summary>
    [Field(
        Label = "Retail Price (UK)",
        Description = "Writes to property alias \"bricksetRetailPriceUk\".",
        SupportsBindings = true,
        SortOrder = 35)]
    public string? RetailPriceUk { get; set; }

    /// <summary>The Canadian retail price in CAD, as reported by LEGO.com. Writes to property alias "bricksetRetailPriceCa".</summary>
    [Field(
        Label = "Retail Price (CA)",
        Description = "Writes to property alias \"bricksetRetailPriceCa\".",
        SupportsBindings = true,
        SortOrder = 36)]
    public string? RetailPriceCa { get; set; }

    /// <summary>The German retail price in EUR, as reported by LEGO.com. Writes to property alias "bricksetRetailPriceDe".</summary>
    [Field(
        Label = "Retail Price (DE)",
        Description = "Writes to property alias \"bricksetRetailPriceDe\".",
        SupportsBindings = true,
        SortOrder = 37)]
    public string? RetailPriceDe { get; set; }

    /// <summary>When Brickset's data for this set was last updated. Writes to property alias "bricksetLastUpdated".</summary>
    [Field(
        Label = "Last Updated",
        Description = "Writes to property alias \"bricksetLastUpdated\".",
        SupportsBindings = true,
        SortOrder = 38)]
    public string? LastUpdated { get; set; }

    /// <summary>
    /// Optional free-text product description, not part of Brickset's API output. Typically
    /// bound from an expression composed of the other fields (e.g. a templated blurb built from
    /// theme/pieces/etc.), and written to a rich-text-editor property. Writes to property alias
    /// "bricksetProductDescription".
    /// </summary>
    [Field(
        Label = "Product Description",
        Description = "Writes to property alias \"bricksetProductDescription\".",
        EditorUiAlias = "Umb.PropertyEditorUi.TextArea",
        SupportsBindings = true,
        SortOrder = 39)]
    public string? ProductDescription { get; set; }

    /// <summary>Culture to write for variant content. Leave blank for invariant.</summary>
    [Field(
        Label = "Culture",
        Description = "Culture code (e.g. en-US) for variant content. Leave blank for invariant. Applies to every property written by this action.",
        SupportsBindings = true,
        SortOrder = 40)]
    public string? Culture { get; set; }

    /// <summary>Segment to write for segmented content. Leave blank for the default segment.</summary>
    [Field(
        Label = "Segment",
        Description = "Segment for segmented content. Leave blank for the default segment. Applies to every property written by this action.",
        SupportsBindings = true,
        SortOrder = 41)]
    public string? Segment { get; set; }
}
