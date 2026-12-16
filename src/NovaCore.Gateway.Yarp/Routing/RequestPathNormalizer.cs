namespace NovaCore.Gateway.Yarp.Routing;

internal static class RequestPathNormalizer
{
    /// <summary>
    /// Turns a request path into the one form that is both checked and forwarded
    /// </summary>
    /// <param name="path">Request path as the server decoded it</param>
    /// <param name="normalized">Path with one leading slash, no empty or dot segments and no path parameters</param>
    /// <returns>False when the path hides something: encoded characters left, control characters or a way above the root</returns>
    internal static bool TryNormalize(
        string path,
        out string normalized)
    {
        normalized = string.Empty;

        var isSuspicious = path.Contains('%') || path.Any(char.IsControl);
        if (isSuspicious) return false;

        List<string> kept = [];
        var segments = path
            .Replace('\\', '/')
            .Split('/', StringSplitOptions.RemoveEmptyEntries);

        foreach (var raw in segments)
        {
            var segment = StripParameters(raw);

            if (segment.Length == 0 || segment == ".") continue;

            if (segment == "..")
            {
                if (kept.Count == 0) return false;

                kept.RemoveAt(kept.Count - 1);
                continue;
            }

            kept.Add(segment);
        }

        normalized = "/" + string.Join('/', kept);

        return true;
    }

    /// <summary>
    /// Whether a path is the prefix or lies below it, comparing whole segments without case
    /// </summary>
    /// <param name="path">Normalized path</param>
    /// <param name="prefix">Prefix starting with a slash</param>
    /// <returns>True when below or equal</returns>
    internal static bool IsUnder(
        string path,
        string prefix)
    {
        var trimmed = prefix.TrimEnd('/');

        return path.Equals(trimmed, StringComparison.OrdinalIgnoreCase)
            || path.StartsWith(
                trimmed + "/",
                StringComparison.OrdinalIgnoreCase);
    }

    private static string StripParameters(string segment)
    {
        var index = segment.IndexOf(';');

        return index < 0 ? segment : segment[..index];
    }
}
