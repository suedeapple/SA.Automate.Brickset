using Umbraco.Automate.Core.Settings;

namespace SA.Automate.Brickset.Connection;

/// <summary>
/// Stores the settings for a Brickset connection in Umbraco Automate.
/// </summary>
public sealed class BricksetConnectionSettings
{
    /// <summary>
    /// The Brickset API key used by this connection.
    /// </summary>
    [Field(
        Label = "API Key",
        Description = "The Brickset API key used by this connection.",
        IsSensitive = true,
        SortOrder = 1)]
    public string ApiKey { get; set; } = "$Umbraco:Automate:Secrets:BricksetApiKey";
}
