using SA.Automate.Brickset.Http;
using Umbraco.Automate.Core.Connections;

namespace SA.Automate.Brickset.Connection;

/// <summary>
/// Defines the Brickset connection type for Umbraco Automate.
/// Stores the API key per connection, and validates it against the
/// Brickset API before saving.
/// </summary>
[ConnectionType("brickset", "Brickset",
    Description = "Connect to the Brickset API using an API key",
    Group = "LEGO",
    Icon = "icon-plugin")]
public sealed class BricksetConnectionType : ConnectionTypeBase<BricksetConnectionSettings>
{
    private readonly IHttpClientFactory _httpClientFactory;

    public BricksetConnectionType(
        ConnectionTypeInfrastructure infrastructure,
        IHttpClientFactory httpClientFactory)
        : base(infrastructure)
    {
        _httpClientFactory = httpClientFactory;
    }

    /// <summary>
    /// Validates the connection by requesting a well-known set using the configured API key.
    /// </summary>
    public override async Task<ConnectionValidationResult> ValidateAsync(
        object? settings,
        CancellationToken cancellationToken)
    {
        if (settings is not BricksetConnectionSettings typed)
            return ConnectionValidationResult.Failure("Connection settings are missing.");

        if (string.IsNullOrWhiteSpace(typed.ApiKey))
            return ConnectionValidationResult.Failure("An API Key is required.");

        using var client = _httpClientFactory.CreateClient();

        return await BricksetRequestHelper.ValidateApiKeyAsync(client, typed.ApiKey, cancellationToken);
    }
}
