using System.Globalization;
using Microsoft.Extensions.Logging;
using SA.Automate.Brickset.Connection;
using SA.Automate.Brickset.Http;
using Umbraco.Automate.Core.Actions;

namespace SA.Automate.Brickset.Actions;

/// <summary>
/// Umbraco Automate action that searches for LEGO sets by free text, theme, and/or year using
/// the Brickset API, using the connection's API key.
/// </summary>
[Action("brickset.SearchSets", "Search Sets",
    Description = "Searches for LEGO sets by free text, theme, and/or year",
    Group = "LEGO",
    Icon = "icon-search",
    ConnectionTypeAlias = "brickset")]
public class SearchSetsAction : ActionBase<SearchSetsSettings, SearchSetsOutput>
{
    private const int DefaultPageSize = 20;

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<SearchSetsAction> _logger;

    public SearchSetsAction(
        ActionInfrastructure infrastructure,
        IHttpClientFactory httpClientFactory,
        ILogger<SearchSetsAction> logger)
        : base(infrastructure)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    /// <summary>
    /// Executes the action by searching for sets matching the configured filters. Returns a
    /// failed result on validation errors, missing configuration, or a non-success API response.
    /// An empty match set is a successful result with zero items, not a failure.
    /// </summary>
    public override async Task<ActionResult> ExecuteAsync(
        ActionContext context,
        CancellationToken cancellationToken)
    {
        var settings = context.GetSettings<SearchSetsSettings>();

        if (string.IsNullOrWhiteSpace(settings.Query) &&
            string.IsNullOrWhiteSpace(settings.Theme) &&
            !settings.Year.HasValue)
        {
            return ActionResult.Failed(
                new ArgumentException("At least one of Query, Theme, or Year must be provided."),
                StepRunErrorCategory.Validation);
        }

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

            var queryParams = new BricksetQueryParams(
                Query: settings.Query,
                Theme: settings.Theme,
                Year: settings.Year?.ToString(CultureInfo.InvariantCulture));

            var result = await BricksetRequestHelper.GetSetsAsync(
                httpClient, apiKey, queryParams,
                pageSize: settings.PageSize ?? DefaultPageSize, pageNumber: 1, extendedData: false, cancellationToken);

            if (!result.IsSuccess)
            {
                _logger.LogError("Brickset API request failed with status {StatusCode}: {ErrorContent}",
                    result.StatusCode, result.RawBody);

                return ActionResult.Failed(
                    new Exception(result.ErrorMessage ?? $"Brickset API returned status {result.StatusCode}"),
                    StepRunErrorCategory.InvalidResponse);
            }

            var sets = (result.Response?.Sets ?? [])
                .Select(set => new BricksetSetSummary
                {
                    SetNumber = set.Number,
                    Name = set.Name,
                    Year = set.Year,
                    Theme = set.Theme,
                    Subtheme = set.Subtheme,
                    Pieces = set.Pieces ?? 0,
                    Minifigs = set.Minifigs ?? 0,
                    ThumbnailUrl = set.Image?.ThumbnailURL,
                    BricksetUrl = set.BricksetURL,
                    Rating = set.Rating,
                    RetailPriceUs = set.LEGOCom?.US?.RetailPrice,
                    RetailPriceUk = set.LEGOCom?.UK?.RetailPrice,
                    RetailPriceCa = set.LEGOCom?.CA?.RetailPrice,
                    RetailPriceDe = set.LEGOCom?.DE?.RetailPrice,
                })
                .ToList();

            _logger.LogInformation("Brickset search matched {MatchCount} sets, returning {ReturnedCount}",
                result.Response?.Matches ?? 0, sets.Count);

            return Success(new SearchSetsOutput
            {
                MatchCount = result.Response?.Matches ?? 0,
                Sets = sets,
                RawResponse = result.RawBody,
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to search sets from Brickset");
            return ActionResult.Failed(ex, StepRunErrorCategory.InvalidResponse);
        }
    }
}
