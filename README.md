# OneWare.StructuredText

Standalone Structured Text language-support plugin for OneWare Studio. Uses the existing OneWare `LanguageServiceLsp` and `TypeAssistanceLanguageService` infrastructure, with the upstream native STruCpp Node.js language server. No shell, batch, PowerShell, browser-worker adapter or runtime launcher file. Independent of RetroPLC, Zephyr and PLC hardware.

## Build and development

Open `OneWare.StructuredText.csproj` in Rider, or build with .NET 10:

```
dotnet build OneWare.StructuredText.csproj -c Debug
```

Launch your unmodified OneWare Studio with `--modules <absolute plugin output directory>` using Rider's executable configuration. Use the existing host version compatible with Essentials 1.0.47. The project generates compatibility.txt. The host SDK source tag 1.0.47 exposes the client configuration and language-ID overrides. Actual SDK compilation has not been run in the preparation environment.

## NativeTool contract (future OneWare.STruCpp work)

The current npm-only STruCpp NativeTool cannot run this plugin's language server. The plugin intentionally reports a missing native server instead of falling back to the browser server. Do not publish the plugin manifest until the future package version is selected and available. `0.8.1.1` is a proposed distinct NativeTool packaging revision, not an upstream STruCpp version; verify OneWare package version ordering and update the manifest accordingly.

```
Packages/NativeTools/
  NodeJS/<installed Node 22 distribution>/bin/node (Linux/macOS)
  NodeJS/<installed Node 22 distribution>/node.exe (Windows)
  STruCpp/
    package.json
    package-lock.json
    node_modules/strucpp/       # existing compiler distribution; unchanged
    LanguageServer/
      package.json              # {"type":"commonjs"} or suitable original VSIX package boundary
      out/server.js             # upstream native bundle, NOT server.browser.js
      bundled-libs/             # preserve upstream resource layout
      runtime/                  # preserve if needed; verify actual archive
```

The future packaging workflow should install the version-pinned npm tarball exactly as before and extract the matching official GitHub VSIX, preserving native server resource paths. Verify checksums and CommonJS execution, include GPL-3.0-only corresponding source and applicable third-party notices, and publish a new package version rather than overwriting 0.8.1. STruCpp and NodeJS are separately installed tools; neither is bundled in this plugin. See [STruCpp v0.8.1](https://github.com/Autonomy-Logic/STruCpp/releases/tag/v0.8.1). No upstream changes required.

For local testing before publication, extract the VSIX in a disposable directory and copy its `extension` contents into `LanguageServer/` in a temporary tool root. Preserve the package boundary and resources. Configure that absolute root under Settings → Languages → Structured Text. Install the existing NodeJS NativeTool normally. Do not overwrite the current STruCpp installation.

## Shell-free launch

OneWare 1.0.47 splits the argument string on spaces. The service passes the absolute server path through the child process environment (`STRUCPP_SERVER`) and supplies three space-free Node arguments, using a fixed CommonJS expression that sets `process.argv` and loads the server. It does not evaluate the path as code. No quoting of paths in the argument string is needed. Node communicates directly over the host's stdin/stdout pipes. The mock launch test exercises this exact argument string, including a path with spaces and a parent ES-module package boundary.

## Scope and compatibility

- Registers `.st`, `.ST` and `.iecst` and TextMate syntax; one native server per workspace.
- Retains indentation and line comment behavior from the existing RetroPLC extension.
- Uses the native `RegexFoldingStrategy` with case-insensitive Structured Text block markers, including nested POUs, declarations, control flow and standalone block-comment delimiters. `ELSE`, `ELSIF` and `UNTIL` do not close folds. This is line-based, not a parser: keywords inside multiline comment bodies, unusual inline or mixed delimiters and malformed blocks can confuse the native stack.
- Responds to `workspace/configuration` with workspace-specific library paths and native auto-discovery settings, using the existing OneWare configuration hook.
- Uses the native server's filesystem discovery. Does not synthesize didOpen messages for every file or implement a custom synchronization layer.
- Rename remains disabled due to the known STruCpp v0.8.1 declaration-range issue.
- Filesystem watching, dependent-document reanalysis, unopened-file references, and actual VSIX server startup are not verified. No custom watcher is introduced at this stage. Validate them before retiring the previous adapter; add only minimal native C# integration if needed.
- Linux/macOS/Windows are intended targets, not yet live verified. The included CI matrix is for development checks only, not a release workflow.

## RetroPLC migration (later)

Do not load both current RetroPLC language registration and this plugin simultaneously. After validating the new plugin, remove the old language registration, grammar, language classes and JS/shell assets from RetroPLC; keep its project system and build functionality. Add OneWare.StructuredText as a plugin dependency and retain tool dependencies needed directly by the build integration. Neither RetroPLC nor OneWare.STruCpp is changed by this source archive.

## Verification

```
python -m unittest discover -s tests
```

Next run an actual native-server handshake (initialize/initialized, configuration response, registration handling, didOpen, diagnostics, completion, shutdown/exit), then open the migrated TestProj with only Main.st open. Verify the unopened ELED_STATE type resolves, and test creation/deletion, saved and unsaved edits, references, libraries, multi-project isolation and paths with spaces. Keep upstream OneWare entirely unchanged.

## License and provenance

MIT extension code, retaining the existing [RetroPLC extension license](https://github.com/pcbpat/RetroPLC_OneWareStudioExtension/blob/main/License.md). The grammar and indentation are adapted from that project. STruCpp is a separate GPL-3.0-only tool; its binaries and source are not included here.
