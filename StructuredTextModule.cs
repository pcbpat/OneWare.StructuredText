using Microsoft.Extensions.DependencyInjection;
using OneWare.Essentials.Helpers;
using OneWare.Essentials.Models;
using OneWare.Essentials.Services;
using OneWare.StructuredText.Helpers;

namespace OneWare.StructuredText;

public sealed class StructuredTextModule : OneWareModuleBase
{
    public const string STruCppPathSetting = "StructuredTextModule_STruCppPath";

    public override void RegisterServices(IServiceCollection services) { }

    public override void Initialize(IServiceProvider serviceProvider)
    {
        var paths = serviceProvider.Resolve<IPaths>();
        serviceProvider.Resolve<ISettingsService>().RegisterSetting("Languages", "Structured Text", STruCppPathSetting,
            new FolderPathSetting("STruCpp installation directory", "", "Automatic (NativeTools/STruCpp)",
                paths.NativeToolsDirectory,
                directory => string.IsNullOrWhiteSpace(directory) || STruCppLocator.Validate(directory) is null)
            {
                HoverDescription = "Select the absolute STruCpp NativeTool folder containing LanguageServer/out/server.js. " +
                                   "Clear the path to use the default installation."
            });

        var languages = serviceProvider.Resolve<ILanguageManager>();
        languages.RegisterTextMateLanguage(LanguageServiceStructuredText.LanguageId,
            "avares://OneWare.StructuredText/Assets/Grammars/structured-text.tmLanguage.json", ".st", ".iecst", ".ST");
        serviceProvider.Resolve<IErrorService>().RegisterErrorSource(LanguageServiceStructuredText.ServiceName);
        serviceProvider.Resolve<IFileIconService>().RegisterFileIcon("FileIcon.Document", ".st");
        languages.RegisterService(typeof(LanguageServiceStructuredText), true, ".st", ".iecst", ".ST");
    }
}
