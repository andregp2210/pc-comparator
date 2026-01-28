using System.Text.Encodings.Web;

namespace PCComparator.Application.Utils;

/// <summary>
/// Provides utilities for sanitizing user input to prevent XSS and injection attacks
/// </summary>
public static class InputSanitizer
{
    private static readonly HtmlEncoder _htmlEncoder = HtmlEncoder.Default;

    /// <summary>
    /// Encodes HTML characters to prevent XSS attacks
    /// </summary>
    /// <param name="input">The input string to sanitize</param>
    /// <returns>HTML-encoded string safe for output</returns>
    public static string SanitizeHtml(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        return _htmlEncoder.Encode(input);
    }

    /// <summary>
    /// Trims and limits the length of input strings
    /// </summary>
    /// <param name="input">The input string</param>
    /// <param name="maxLength">Maximum allowed length</param>
    /// <returns>Trimmed and length-limited string</returns>
    public static string TrimAndLimit(string? input, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        var trimmed = input.Trim();
        return trimmed.Length > maxLength ? trimmed[..maxLength] : trimmed;
    }

    /// <summary>
    /// Removes potentially dangerous characters from file paths
    /// </summary>
    /// <param name="filename">The filename to sanitize</param>
    /// <returns>Sanitized filename</returns>
    public static string SanitizeFilename(string? filename)
    {
        if (string.IsNullOrWhiteSpace(filename))
            return string.Empty;

        // Remove path traversal attempts
        var sanitized = filename.Replace("..", "").Replace("/", "").Replace("\\", "");

        // Remove invalid filename characters
        foreach (var invalidChar in Path.GetInvalidFileNameChars())
        {
            sanitized = sanitized.Replace(invalidChar.ToString(), "");
        }

        return sanitized.Trim();
    }

    /// <summary>
    /// Validates and sanitizes SQL-like patterns (for LIKE queries)
    /// </summary>
    /// <param name="input">The search pattern</param>
    /// <returns>Sanitized pattern safe for LIKE queries</returns>
    public static string SanitizeSearchPattern(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        // Escape SQL LIKE wildcards if not intended
        return input.Trim()
            .Replace("[", "[[]")
            .Replace("%", "[%]")
            .Replace("_", "[_]");
    }
}
