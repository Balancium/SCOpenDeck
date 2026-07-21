using SCStreamDeck.Logging;
using System.Security;

namespace SCStreamDeck.Common;

/// <summary>
///     Provides secure path validation to prevent path traversal attacks.
///     Validates that file paths stay within expected base directories.
/// </summary>
public static class SecurePathValidator
{
    /// <summary>
    ///     Validates that a path is safe and within the specified base directory.
    /// </summary>
    /// <param name="path">The path to validate.</param>
    /// <param name="baseDirectory">The base directory that the path must be within.</param>
    /// <param name="normalizedPath">The normalized full path if valid, empty string otherwise.</param>
    /// <returns>True if the path is valid and safe, false otherwise.</returns>
    public static bool IsValidPath(string path, string baseDirectory, out string normalizedPath)
    {
        normalizedPath = string.Empty;

        if (HasMissingInput(path, baseDirectory))
        {
            return false;
        }

        if (IsBlockedBaseDirectory(baseDirectory) ||
            IsForeignAbsolutePath(path) ||
            ContainsTraversalSequence(path))
        {
            return false;
        }

        return TryNormalizeWithinBase(path, baseDirectory, out normalizedPath);
    }

    private static bool HasMissingInput(string path, string baseDirectory) =>
        string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(baseDirectory);

    private static bool IsBlockedBaseDirectory(string baseDirectory) =>
        baseDirectory.Contains("Windows", StringComparison.OrdinalIgnoreCase) ||
        baseDirectory.Contains("System32", StringComparison.OrdinalIgnoreCase) ||
        baseDirectory.StartsWith(@"\\", StringComparison.Ordinal) ||
        !Directory.Exists(baseDirectory);

    private static bool ContainsTraversalSequence(string path)
    {
        if (path.Contains("....", StringComparison.Ordinal))
        {
            return true;
        }

        string normalizedSeparators = path.Replace('\\', '/');

        return normalizedSeparators
        .Split('/', StringSplitOptions.RemoveEmptyEntries)
        .Any(segment => segment.Equals("..", StringComparison.Ordinal));
    }

    private static bool IsForeignAbsolutePath(string path)
    {
        if (OperatingSystem.IsWindows())
        {
            return false;
        }

        string trimmedPath = path.Trim();

        return IsWindowsDriveAbsolutePath(trimmedPath) ||
        IsWindowsNetworkOrDevicePath(trimmedPath);
    }

    private static bool IsWindowsDriveAbsolutePath(string path) =>
    path.Length >= 3 &&
    IsAsciiLetter(path[0]) &&
    path[1] == ':' &&
    path[2] is '\\' or '/';

    private static bool IsWindowsNetworkOrDevicePath(string path) =>
    path.StartsWith(@"\\", StringComparison.Ordinal);

    private static bool IsAsciiLetter(char value) =>
    value is >= 'A' and <= 'Z' or >= 'a' and <= 'z';

    private static string NormalizeSeparatorsForCurrentPlatform(string path) =>
    path
    .Replace('\\', Path.DirectorySeparatorChar)
    .Replace('/', Path.DirectorySeparatorChar);

    private static bool TryNormalizeWithinBase(
        string path,
        string baseDirectory,
        out string normalizedPath)
    {
        try
        {
            string fullBase = Path.GetFullPath(baseDirectory);
            string platformPath = NormalizeSeparatorsForCurrentPlatform(path);
            string fullPath = Path.GetFullPath(Path.Combine(fullBase, platformPath));

            string fullBaseWithSeparator =
            Path.TrimEndingDirectorySeparator(fullBase) +
            Path.DirectorySeparatorChar;

            StringComparison comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

            if (fullPath.Equals(fullBase, comparison) ||
                fullPath.StartsWith(fullBaseWithSeparator, comparison))
            {
                normalizedPath = fullPath;
                return true;
            }

            normalizedPath = string.Empty;
            return false;
        }
        catch (Exception ex) when (
            ex is ArgumentException or
            SecurityException or
            NotSupportedException or
            PathTooLongException)
        {
            Log.Err(
                $"[{nameof(SecurePathValidator)}] Invalid path '{path}'",
                    ex);

            normalizedPath = string.Empty;
            return false;
        }
    }


    /// <summary>
    ///     Gets a secure, validated path or throws a SecurityException if validation fails.
    /// </summary>
    /// <param name="path">The path to validate.</param>
    /// <param name="baseDirectory">The base directory that the path must be within.</param>
    /// <returns>The normalized full path.</returns>
    public static string GetSecurePath(string path, string baseDirectory) =>
        !IsValidPath(path, baseDirectory, out string normalized)
            ? throw new SecurityException($"Invalid or unsafe path detected. Path must be within: {baseDirectory}")
            : normalized;

    /// <summary>
    ///     Validates a path without requiring a specific base directory.
    ///     Only ensures the path is well-formed and resolves to an absolute path.
    /// </summary>
    /// <param name="path">The path to validate.</param>
    /// <param name="normalizedPath">The normalized full path if valid.</param>
    /// <returns>True if the path is well-formed, false otherwise.</returns>
    public static bool TryNormalizePath(string path, out string normalizedPath)
    {
        normalizedPath = string.Empty;

        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        string candidate = path.Trim();

        if (candidate.Contains('\0'))
        {
            return false;
        }

        if (candidate.Count(c => c == ':') > 1)
        {
            return false;
        }

        try
        {
            if (IsWindowsDriveAbsolutePath(candidate) ||
                IsWindowsNetworkOrDevicePath(candidate))
            {
                normalizedPath = NormalizeWindowsPath(candidate);
                return true;
            }

            string platformPath =
            NormalizeSeparatorsForCurrentPlatform(candidate);

            normalizedPath = Path.GetFullPath(platformPath);
            return true;
        }
        catch (Exception ex) when (
            ex is ArgumentException or
            SecurityException or
            NotSupportedException or
            PathTooLongException)
        {
            Log.Err(
                $"[{nameof(SecurePathValidator)}] Invalid path '{path}'",
                    ex);

            normalizedPath = string.Empty;
            return false;
        }
    }

    private static string NormalizeWindowsPath(string path)
    {
        string normalized = path.Replace('/', '\\');

        bool isNetworkPath =
        normalized.StartsWith(@"\\", StringComparison.Ordinal);

        string prefix = isNetworkPath ? @"\\" : string.Empty;
        string remainder = isNetworkPath
        ? normalized[2..]
        : normalized;

        while (remainder.Contains(@"\\", StringComparison.Ordinal))
        {
            remainder = remainder.Replace(
                @"\\",
                @"\",
                StringComparison.Ordinal);
        }

        return prefix + remainder;
    }
}
