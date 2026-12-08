namespace CastingStars.Services.Common;

/// <summary>
/// Позволява само абсолютни http/https адреси.
/// Така се предотвратяват връзки от вида javascript:... (XSS).
/// </summary>
public static class UrlValidator
{
    public static bool IsSafeOrEmpty(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return true;

        return Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
               && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
