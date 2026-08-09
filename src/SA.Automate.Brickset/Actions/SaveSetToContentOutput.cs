using System;
using System.Collections.Generic;

namespace SA.Automate.Brickset.Actions;

/// <summary>
/// Output produced by the Save Set To Content action.
/// </summary>
public sealed class SaveSetToContentOutput
{
    /// <summary>Gets the key of the content item that was targeted.</summary>
    public Guid ContentKey { get; init; }

    /// <summary>Gets the culture that was targeted (null for invariant).</summary>
    public string? Culture { get; init; }

    /// <summary>Gets the segment that was targeted (null for the default segment).</summary>
    public string? Segment { get; init; }

    /// <summary>Gets the hardcoded property aliases that were actually written (only fields with a supplied value are included).</summary>
    public IReadOnlyList<string> UpdatedPropertyAliases { get; init; } = [];

    /// <summary>Gets the hardcoded property aliases that had a supplied value but were skipped because the content type doesn't have that property.</summary>
    public IReadOnlyList<string> SkippedPropertyAliases { get; init; } = [];

    /// <summary>Gets whether the content item's node name was changed.</summary>
    public bool NodeNameUpdated { get; init; }
}
