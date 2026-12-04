using OneWare.Essentials.Services;

namespace OneWare.StructuredText.Helpers;

internal static class STruCppLocator
{
    internal static string ServerPath(string directory) => Path.Combine(directory, "LanguageServer", "out", "server.js");

    public static string? Find(IPaths paths, ISettingsService settings, out string? problem)
    {
        var configured = settings.GetSettingValue<string>(StructuredTextModule.STruCppPathSetting);
        var automatic = string.IsNullOrWhiteSpace(configured);
        var directory = automatic ? Path.Combine(paths.NativeToolsDirectory, "STruCpp") : configured;
        problem = Validate(directory);
        if (problem is null) return Path.GetFullPath(directory!);
        problem = $"STruCpp installation '{directory}': {problem} " +
            (automatic ? "Install a NativeTool release containing the native VSIX server. The old npm-only release is insufficient."
                       : "Correct or clear the installation directory in Settings → Languages → Structured Text.");
        return null;
    }

    public static string? Validate(string? directory)
    {
        if (string.IsNullOrWhiteSpace(directory) || !Path.IsPathFullyQualified(directory))
            return "The installation directory must be an absolute path.";
        if (!File.Exists(ServerPath(directory)))
            return "LanguageServer/out/server.js is missing.";
        // A package boundary prevents inheritance of the compiler distribution's module type.
        if (!File.Exists(Path.Combine(directory, "LanguageServer", "package.json")))
            return "LanguageServer/package.json is missing (a CommonJS package boundary is required).";
        if (!Directory.Exists(Path.Combine(directory, "LanguageServer", "bundled-libs")))
            return "LanguageServer/bundled-libs is missing.";
        return null;
    }
}
