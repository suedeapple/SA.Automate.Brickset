using Umbraco.Automate.Core.Settings;

namespace SA.Automate.Brickset.Actions;

/// <summary>
/// Defines the configurable settings for the Get Set By Number action in Umbraco Automate.
/// </summary>
public class GetSetByNumberSettings
{
    /// <summary>The set number to look up. Required.</summary>
    [Field(
        Label = "Set Number",
        Description = "The LEGO set number to look up, e.g. \"71043\" or \"71043-1\". If no variant suffix (e.g. \"-1\") is given, \"-1\" is assumed. Supports bindings.",
        SupportsBindings = true,
        SortOrder = 1)]
    public string SetNumber { get; set; } = string.Empty;
}
