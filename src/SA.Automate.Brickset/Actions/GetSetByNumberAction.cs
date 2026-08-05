using Microsoft.Extensions.Logging;
using SA.Automate.Brickset.Connection;
using SA.Automate.Brickset.Http;
using Umbraco.Automate.Core.Actions;

namespace SA.Automate.Brickset.Actions;

/// <summary>
/// Umbraco Automate action that looks up a single LEGO set by its set number from the Brickset
/// API, using the connection's API key.
/// </summary>
[Action("brickset.GetSetByNumber", "Get Set By Number",
    Description = "Looks up a single LEGO set by its set number",
    Group = "LEGO",
    Icon = "icon-box-alt",
    ConnectionTypeAlias = "brickset")]
public class GetSetByNumberAction : ActionBase<GetSetByNumberSettings, GetSetByNumberOutput>
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<GetSetByNumberAction> _logger;

    public GetSetByNumberAction(
        ActionInfrastructure infrastructure,
        IHttpClientFactory httpClientFactory,
        ILogger<GetSetByNumberAction> logger)
        : base(infrastructure)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    /// <summary>
    /// Executes the action by requesting the set matching the configured set number from the
    /// Brickset API. Returns a failed result on validation errors, missing configuration, a
    /// non-success API response, or when no matching set is found.
    /// </summary>
    public override async Task<ActionResult> ExecuteAsync(
        ActionContext context,
        CancellationToken cancellationToken)
    {
        var settings = context.GetSettings<GetSetByNumberSettings>();

        if (string.IsNullOrWhiteSpace(settings.SetNumber))
        {
            return ActionResult.Failed(
                new ArgumentException("Set Number is required."),
                StepRunErrorCategory.Validation);
        }

        var setNumber = BricksetRequestHelper.ResolveSetNumber(settings.SetNumber);

        var connectionSettings = context.Connection?.GetSettings<BricksetConnectionSettings>();
        var apiKey = connectionSettings?.ApiKey;

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return ActionResult.Failed(
                new ArgumentException("A Brickset API Key is not configured on the connection."),
                StepRunErrorCategory.Validation);
        }

        try
        {
            var httpClient = _httpClientFactory.CreateClient();

            var result = await BricksetRequestHelper.GetSetsAsync(
                httpClient, apiKey, new Http.BricksetQueryParams(SetNumber: setNumber),
                pageSize: 1, pageNumber: 1, extendedData: false, cancellationToken);

            if (!result.IsSuccess)
            {
                _logger.LogError("Brickset API request failed with status {StatusCode}: {ErrorContent}",
                    result.StatusCode, result.RawBody);

                return ActionResult.Failed(
                    new Exception(result.ErrorMessage ?? $"Brickset API returned status {result.StatusCode}"),
                    StepRunErrorCategory.InvalidResponse);
            }

            var set = result.Response?.Sets?.FirstOrDefault();

            if (set is null)
            {
                return ActionResult.Failed(
                    new Exception($"No Brickset set found matching set number \"{setNumber}\"."),
                    StepRunErrorCategory.InvalidResponse);
            }

            _logger.LogInformation("Retrieved Brickset set {SetNumber} ({Name})", set.Number, set.Name);

            return Success(new GetSetByNumberOutput
            {
                SetId = set.SetID,
                Name = set.Name,
                SetNumber = set.Number,
                Year = set.Year,
                Theme = set.Theme,
                Subtheme = set.Subtheme,
                Pieces = set.Pieces ?? 0,
                Minifigs = set.Minifigs ?? 0,
                ImageUrl = set.Image?.ImageURL,
                ThumbnailUrl = set.Image?.ThumbnailURL,
                BricksetUrl = set.BricksetURL,
                Rating = set.Rating,
                ReviewCount = set.ReviewCount,
                PackagingType = set.PackagingType,
                Availability = set.Availability,
                InstructionsCount = set.InstructionsCount,
                AgeMin = set.AgeRange?.Min,
                AgeMax = set.AgeRange?.Max,
                DimensionsHeight = set.Dimensions?.Height,
                DimensionsWidth = set.Dimensions?.Width,
                DimensionsDepth = set.Dimensions?.Depth,
                DimensionsWeight = set.Dimensions?.Weight,
                Ean = set.Barcode?.EAN,
                Upc = set.Barcode?.UPC,
                RetailPriceUs = set.LEGOCom?.US?.RetailPrice,
                RetailPriceUk = set.LEGOCom?.UK?.RetailPrice,
                RetailPriceCa = set.LEGOCom?.CA?.RetailPrice,
                RetailPriceDe = set.LEGOCom?.DE?.RetailPrice,
                LastUpdated = set.LastUpdated,
                RawResponse = result.RawBody,
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get set {SetNumber} from Brickset", setNumber);
            return ActionResult.Failed(ex, StepRunErrorCategory.InvalidResponse);
        }
    }
}
