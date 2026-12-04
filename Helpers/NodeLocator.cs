using OneWare.Essentials.Services;

namespace OneWare.StructuredText.Helpers;

internal static class NodeLocator
{
    public static string? Find(IPaths paths)
    {
        var root = Path.Combine(paths.NativeToolsDirectory, "NodeJS");
        var executableName = OperatingSystem.IsWindows() ? "node.exe" : "node";
        if (!Directory.Exists(root)) return null;
        try
        {
            // Match the existing shared NativeTool convention: a single installed distribution.
            var executable = Directory.EnumerateFiles(root, executableName, SearchOption.AllDirectories)
                .FirstOrDefault();
            return executable is null ? null : Path.GetFullPath(executable);
        }
        catch (IOException) { return null; }
        catch (UnauthorizedAccessException) { return null; }
    }
}
