using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using SA.Automate.Brickset.Models;
using Umbraco.Automate.Core.Connections;

namespace SA.Automate.Brickset.Http;

/// <summary>
/// Shared request-building logic for talking to the Brickset API, used by both the
/// connection type and the actions so the endpoint and key resolution only need to be defined once.
/// </summary>
internal static partial class BricksetRequestHelper
{
    private const string BaseUrl = "https://brickset.com/api/v3.asmx";

    /// <summary>
    /// A well-known set number used to verify an API key without requiring the caller to supply one.
    /// </summary>
    private const string TestSetNumber = "71043-1";

    private static readonly JsonSerializerOptions QueryParamsJsonOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>
    /// Resolves a user-entered set number to the form the Brickset API expects. Brickset set
    /// numbers include a variant suffix (e.g. "71043-1"); if the caller didn't include one,
    /// "-1" is assumed since that's the primary release for the vast majority of sets.
    /// </summary>
    public static string ResolveSetNumber(string input)
    {
        var trimmed = input.Trim();
        return VariantSuffixRegex().IsMatch(trimmed) ? trimmed : $"{trimmed}-1";
    }

    /// <summary>
    /// Requests sets matching <paramref name="queryParams"/> from the Brickset API <c>getSets</c>
    /// method. <c>userHash</c> is always sent as an empty string, which is sufficient for
    /// anonymous/public set lookups (no Brickset account login is required).
    /// </summary>
    public static async Task<BricksetGetSetsResult> GetSetsAsync(
        HttpClient client,
        string apiKey,
        BricksetQueryParams queryParams,
        int? pageSize,
        int? pageNumber,
        bool extendedData,
        CancellationToken cancellationToken)
    {
        var paramsJson = JsonSerializer.Serialize(queryParams, QueryParamsJsonOptions);

        var url = $"{BaseUrl}/getSets?apiKey={Uri.EscapeDataString(apiKey)}&userHash=&params={Uri.EscapeDataString(paramsJson)}";

        if (pageSize.HasValue)
        {
            url += $"&pageSize={pageSize.Value}";
        }

        if (pageNumber.HasValue)
        {
            url += $"&pageNumber={pageNumber.Value}";
        }

        url += $"&extendedData={(extendedData ? "true" : "false")}";

        using var response = await client.GetAsync(url, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return new BricksetGetSetsResult(false, null, TryParseErrorMessage(body), body, response.StatusCode);
        }

        var parsed = JsonSerializer.Deserialize<BricksetGetSetsResponse>(body);

        if (!string.Equals(parsed?.Status, "success", StringComparison.OrdinalIgnoreCase))
        {
            var errorMessage = TryParseErrorMessage(body) ?? $"Brickset API returned status \"{parsed?.Status}\".";
            return new BricksetGetSetsResult(false, parsed, errorMessage, body, response.StatusCode);
        }

        return new BricksetGetSetsResult(true, parsed, null, body, response.StatusCode);
    }

    /// <summary>
    /// Validates an API key with a lightweight request for a well-known set, used to power the
    /// back office "Test connection" action.
    /// </summary>
    public static async Task<ConnectionValidationResult> ValidateApiKeyAsync(
        HttpClient client,
        string apiKey,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await GetSetsAsync(
                client, apiKey, new BricksetQueryParams(SetNumber: TestSetNumber),
                pageSize: 1, pageNumber: 1, extendedData: false, cancellationToken);

            return result.IsSuccess
                ? ConnectionValidationResult.Success("Connected")
                : ConnectionValidationResult.Failure(
                    result.ErrorMessage ?? $"Brickset rejected the request with status {(int)result.StatusCode} ({result.StatusCode}).");
        }
        catch (Exception ex)
        {
            return ConnectionValidationResult.Failure("Could not reach the Brickset server.", [ex.Message]);
        }
    }

    private static string? TryParseErrorMessage(string body)
    {
        try
        {
            return JsonSerializer.Deserialize<BricksetErrorResponse>(body)?.Message;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    [GeneratedRegex(@"-\d+$")]
    private static partial Regex VariantSuffixRegex();
}

/// <summary>
/// The query parameters accepted by the Brickset API <c>getSets</c> method's <c>params</c> value.
/// </summary>
internal sealed record BricksetQueryParams(
    [property: JsonPropertyName("setNumber")] string? SetNumber = null,
    [property: JsonPropertyName("query")] string? Query = null,
    [property: JsonPropertyName("theme")] string? Theme = null,
    [property: JsonPropertyName("year")] string? Year = null);

/// <summary>
/// The outcome of a Brickset <c>getSets</c> request.
/// </summary>
internal sealed record BricksetGetSetsResult(bool IsSuccess, BricksetGetSetsResponse? Response, string? ErrorMessage, string RawBody, HttpStatusCode StatusCode);
