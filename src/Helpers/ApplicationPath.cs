namespace OpcPlc.Helpers;

using System;
using System.IO;

/// <summary>
/// Resolves application input files independently of the process working directory.
/// </summary>
public static class ApplicationPath
{
    /// <summary>
    /// Resolves a relative path from the published application directory while
    /// leaving absolute paths unchanged.
    /// </summary>
    public static string Resolve(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || Path.IsPathRooted(path))
        {
            return path;
        }

        return Path.GetFullPath(path, AppContext.BaseDirectory);
    }
}
