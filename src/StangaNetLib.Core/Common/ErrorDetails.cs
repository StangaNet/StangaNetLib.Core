using System.Runtime.CompilerServices;

namespace StangaNetLib.Core.Common;

/// <summary>
/// Attaches structured, JSON-serializable details to an <see cref="Error"/> instance, for example the limit a
/// validation broke (<c>{ "maxSizeBytes": 10485760 }</c>). HTTP integrations such as StangaNetLib.AspNetCore render
/// them as the <c>details</c> member of the error response.
/// </summary>
/// <remarks>
/// <see cref="Error"/> is a sealed record, so details are bound to the instance by reference identity rather than
/// added by subclassing: an equal error built separately, or a copy made with <c>with</c>, carries no details.
/// Lives in Core so domain and application layers can attach details without referencing ASP.NET Core.
/// Never put secrets or personal data of third parties in details.
/// </remarks>
public static class ErrorDetails
{
    private static readonly ConditionalWeakTable<Error, IReadOnlyDictionary<string, object?>> Table = new();

    /// <summary>Attaches <paramref name="details"/> to <paramref name="error"/> and returns the same instance.</summary>
    /// <param name="error">The error to annotate.</param>
    /// <param name="details">JSON-serializable details; replaces any details already attached.</param>
    public static Error WithDetails(this Error error, IReadOnlyDictionary<string, object?> details)
    {
        ArgumentNullException.ThrowIfNull(error);
        ArgumentNullException.ThrowIfNull(details);
        Table.AddOrUpdate(error, details);
        return error;
    }

    /// <summary>Returns the details attached to <paramref name="error"/>, if any.</summary>
    /// <param name="error">The error.</param>
    /// <param name="details">The attached details, or <see langword="null"/>.</param>
    public static bool TryGetDetails(this Error error, out IReadOnlyDictionary<string, object?>? details)
    {
        ArgumentNullException.ThrowIfNull(error);
        return Table.TryGetValue(error, out details);
    }
}
