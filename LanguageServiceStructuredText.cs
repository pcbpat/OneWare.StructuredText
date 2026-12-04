using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using OmniSharp.Extensions.LanguageServer.Client;
using OmniSharp.Extensions.LanguageServer.Protocol.Client;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using OmniSharp.Extensions.LanguageServer.Protocol.Workspace;
using OneWare.Essentials.Helpers;
using OneWare.Essentials.LanguageService;
using OneWare.Essentials.Services;
using OneWare.Essentials.ViewModels;
using OneWare.StructuredText.Helpers;

namespace OneWare.StructuredText;

public sealed class LanguageServiceStructuredText(string workspace, IPaths paths, ISettingsService settings, ILogger logger)
    : LanguageServiceLsp(ServiceName, workspace)
{
    internal const string ServiceName = "STruCpp";
    internal const string LanguageId = "structured-text";
    private const string ServerVariable = "STRUCPP_SERVER";

    // OneWare 1.0.47 splits Arguments on spaces. Keep each argument space-free;
    // pass the absolute server path via the process environment instead.
    // No shell, eval of external text, transport adapter, or user-supplied code.
    internal const string NodeArguments = "--input-type=commonjs -e process.argv=[process.execPath,process.env.STRUCPP_SERVER,\"--stdio\"];require(process.argv[1])";

    private string? _serverPath;
    private string? _reportedProblem;

    public override Task ActivateAsync()
    {
        if (IsActivated) return Task.CompletedTask;
        var node = NodeLocator.Find(paths);
        if (node is null)
            return ReportProblem("NodeJS NativeTool is missing or inaccessible. Install NodeJS through OneWare's Extension Manager.");
        var home = STruCppLocator.Find(paths, settings, out var problem);
        if (home is null) return ReportProblem(problem ?? "STruCpp NativeTool not found.");

        _serverPath = STruCppLocator.ServerPath(home);
        ExecutablePath = node;
        Arguments = NodeArguments;
        _reportedProblem = null;
        return base.ActivateAsync();
    }

    private Task ReportProblem(string problem)
    {
        if (_reportedProblem != problem)
        {
            _reportedProblem = problem;
            logger.Warning($"Structured Text language server unavailable. {problem}");
        }
        return Task.CompletedTask;
    }

    public override IReadOnlyCollection<KeyValuePair<string, string>> GetExtraEnvironmentVariables() =>
        [new(ServerVariable, _serverPath ?? throw new InvalidOperationException("Server path was not resolved."))];

    protected override string GetLanguageId(string fullPath) => LanguageId;

    protected override void ConfigureClientOptions(LanguageClientOptions options)
    {
        // The native server asks for the strucpp section after initialized.
        // Keep configuration workspace-scoped; no global settings or process environment mutation.
        options.OnConfiguration(request => Task.FromResult(new Container<JToken>(request.Items.Select(item =>
        {
            var configuration = new JObject
            {
                ["libraryPaths"] = new JArray(Path.Combine(workspace, "Libraries")),
                ["autoDiscoverLibraries"] = true,
                ["outputDirectory"] = "./Build",
                ["autoAnalyze"] = true,
                ["analyzeDelay"] = 400,
                ["formatOnSave"] = false
            };
            return item.Section switch
            {
                "strucpp" => (JToken)configuration,
                null or "" => new JObject { ["strucpp"] = configuration },
                _ => JValue.CreateNull()
            };
        }))));
    }

    public override ITypeAssistance GetTypeAssistance(IEditor editor) => new TypeAssistanceStructuredText(editor, this);

    // Retain the existing safety restriction: v0.8.1 rename can replace a full declaration.
    public override Task<RangeOrPlaceholderRange?> PrepareRenameAsync(string fullPath, Position pos) =>
        Task.FromResult<RangeOrPlaceholderRange?>(null);

    public override Task<WorkspaceEdit?> RequestRenameAsync(string fullPath, Position pos, string newName) =>
        Task.FromResult<WorkspaceEdit?>(null);
}
