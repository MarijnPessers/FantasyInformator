# Serilog

How Serilog works and how we use it. A fact without "Verified" is unverified; ❌ marks what is still unknown.

## Version

- We use `Serilog.AspNetCore` 11.0.1, in the App project only. Source: https://www.nuget.org/packages/Serilog.AspNetCore, read 4 Dec 2026.
  - 11.0.1 is the newest stable version (4 Dec 2026); the one before is 11.0.0 (18 Nov 2026). No newer prerelease: 11.0.1-dev-02505 (3 Dec 2026) sorts before 11.0.1.
  - It targets net462, netstandard2.0, netstandard2.1, net10.0 and net11.0.
  - License: Apache-2.0.
- Its dependencies for net11.0 (the same for net10.0), all minimum versions: `Serilog` 4.4.2, `Serilog.Extensions.Hosting` 11.0.1, `Serilog.Formatting.Compact` 3.1.0, `Serilog.Settings.Configuration` 11.0.1, `Serilog.Sinks.Console` 6.1.2, `Serilog.Sinks.Debug` 3.0.1 and `Serilog.Sinks.File` 7.0.0. So the console sink and reading from `appsettings.json` need no extra package.

## Where to look

- `serilog/serilog-aspnetcore` and `serilog/serilog-settings-configuration` on GitHub were archived on 4 Dec 2026 and are read-only. Development moved into `serilog/serilog`:
  - https://github.com/serilog/serilog/tree/main/src/Serilog.AspNetCore/README.md
  - https://github.com/serilog/serilog/tree/main/src/Serilog.Settings.Configuration/README.md (not read yet)

## Registering

Source: the Serilog.AspNetCore README, read 4 Dec 2026.

- `builder.Services.AddSerilog()` registers Serilog with the static `Log.Logger`. `builder.Services.AddSerilog((services, lc) => lc ...)` configures the logger in a callback that also gets the service provider.
- After `AddSerilog`, every `ILogger` and `ILogger<T>` that ASP.NET injects writes through Serilog: "All loggers will use the same underlying implementation, levels, and destinations."
- The README says to remove the `"Logging"` section from the `appsettings.*.json` files.
- A bootstrap logger (`CreateBootstrapLogger()`, two-stage initialization) logs errors during startup, before the host is built. The README offers it as an option, not as required. Its downside: services from the ASP.NET Core host aren't available yet. The final logger replaces the bootstrap logger completely, so a sink wanted in both must be listed in both.

### How we register

- `WebApplicationBuilderExtensions.AddSerilog()` in the App calls `builder.Services.AddSerilog((_, loggerConfiguration) => loggerConfiguration.ReadFrom.Configuration(builder.Configuration))`. `Program.cs` calls `builder.AddSerilog()`.
- The levels and the sinks are all in `appsettings.json`, so a sink can change without a rebuild.
- `WriteTo.Console()` in code without a format provider gives warning CA1305, because the method has an optional `IFormatProvider`. Source: Visual Studio, 4 Dec 2026. In `appsettings.json` the analyzer doesn't see it; we still pass `CultureInfo.InvariantCulture` there, so dates and numbers in the log look the same on every PC.
- No bootstrap logger.

## Settings

Source: the README of https://github.com/serilog/serilog-settings-configuration, read 4 Dec 2026.

- `ReadFrom.Configuration(configuration)` takes an `IConfiguration` and reads the top-level `Serilog` section by default. The overload `ReadFrom.Configuration(IConfiguration configuration, ConfigurationReaderOptions options)` can read another section through `SectionName`.
- The section's shape:
  - `"MinimumLevel": { "Default": "Information", "Override": { "Microsoft": "Warning", "System": "Warning" } }`
  - `"WriteTo": [ { "Name": "Console" } ]`, or the short form `"WriteTo": [ "Console" ]`
- `MinimumLevel.Override` sets another minimum level per logging source. A change to an existing `Default` or `Override` key applies while the app runs; a new key under `Override` doesn't.
- How an override matches. Source: `LoggerMinimumLevelConfiguration.cs` and `LevelOverrideMap.cs` in `src/Serilog/` of https://github.com/serilog/serilog (`main`), read 4 Dec 2026.
  - A key is "the (partial) namespace or type name to set the override for".
  - It matches a log message whose source (`SourceContext`) equals the key, or starts with the key followed by a `.`, ignoring case. So `Microsoft.AspNetCore` matches `Microsoft.AspNetCore.Routing`, but not `Microsoft.AspNetCoreX`.
  - The keys are tried longest first, so the most specific key wins.
  - A source without a matching key gets `Default`.
- `ReadFrom.Configuration` reads only the sections it names: `LevelSwitches`, `FilterSwitches`, `MinimumLevel`, `Enrich`, `Properties`, `Filter`, `Destructure`, `WriteTo`, `AuditTo` and `Using`. Any other key in the `Serilog` section, such as `Custom`, is never read and throws nothing. One exception: when no `Using` is given and no Serilog package is found (such as in a single-file bundle), any key other than `LevelSwitches`, `MinimumLevel` and `Properties` makes it throw. Source: `src/Serilog.Settings.Configuration/Settings/Configuration/ConfigurationReader.cs` in https://github.com/serilog/serilog (`main`), read 4 Dec 2026.
- ❌ Not verified: that a source's `SourceContext` is the category of `ILogger<T>`, the full name of `T`. `src/Serilog.Extensions.Logging/SerilogLogger.cs` gave a 404.
- `"Using"` can be left out in .NET Core projects: Serilog finds every referenced package with "Serilog" in its name through `.deps.json`. That doesn't work in a single-file bundle.
- ❌ Not known: the namespace of `ReadFrom.Configuration`. We use `using Serilog;`; not verified by a build.
- Since version 7.0.0, values from the configuration are converted with `CultureInfo.InvariantCulture` when `ReadFrom.Configuration(IConfiguration, ConfigurationReaderOptions)` is used; the obsolete methods use the current culture. That is about reading the settings, not about how the log is written. Source: https://github.com/serilog/serilog/tree/main/src/Serilog.Settings.Configuration/README.md, read 4 Dec 2026.
- An argument can be a static member with `"Type::Member, Assembly"`, such as `"encoding": "System.Text.Encoding::UTF8"` or `"theme": "Serilog.Sinks.SystemConsole.Themes.AnsiConsoleTheme::Code, Serilog.Sinks.Console"`. Same source.
- In `StringArgumentValue.cs`, that static-member syntax is tried for every parameter type except `string`, before the interface check, and the result isn't checked against the parameter type. So `"formatProvider": "System.Globalization.CultureInfo::InvariantCulture"` should bind to `IFormatProvider?`; not verified by a run. A plain `"System.Globalization.CultureInfo"` throws, because an interface parameter then needs a type with a parameterless constructor. No code there passes `ConfigurationReaderOptions.FormatProvider` to a sink's `formatProvider`; the binding code that calls it wasn't read. Source: https://raw.githubusercontent.com/serilog/serilog/main/src/Serilog.Settings.Configuration/Settings/Configuration/StringArgumentValue.cs, read 4 Dec 2026.

## Console sink

- `WriteTo.Console` has two overloads. Source: https://raw.githubusercontent.com/serilog/serilog/main/src/Serilog.Sinks.Console/ConsoleLoggerConfigurationExtensions.cs, read 4 Dec 2026 (`main`, not the 6.1.2 tag).
  - Text: `Console(this LoggerSinkConfiguration sinkConfiguration, LogEventLevel restrictedToMinimumLevel = LevelAlias.Minimum, string outputTemplate = DefaultConsoleOutputTemplate, IFormatProvider? formatProvider = null, LoggingLevelSwitch? levelSwitch = null, LogEventLevel? standardErrorFromLevel = null, ConsoleTheme? theme = null, bool applyThemeToRedirectedOutput = false, object? syncRoot = null)`. `formatProvider`: "Supplies culture-specific formatting information, or null."
  - Formatter: `Console(this LoggerSinkConfiguration sinkConfiguration, ITextFormatter formatter, LogEventLevel restrictedToMinimumLevel = LevelAlias.Minimum, LoggingLevelSwitch? levelSwitch = null, LogEventLevel? standardErrorFromLevel = null, object? syncRoot = null)`, without a format provider.

## Our settings

- `appsettings.json` and `appsettings.example.json` hold this `Serilog` section, in place of the former `"Logging"` section:

  ```json
  "Serilog": {
    "MinimumLevel": { "Default": "Information", "Override": { "Microsoft.AspNetCore": "Warning" } },
    "WriteTo": [ { "Name": "Console", "Args": { "formatProvider": "System.Globalization.CultureInfo::InvariantCulture" } } ]
  }
  ```

- The App has no `appsettings.Development.json`: it held the same values as `appsettings.json`.
- Our own logging setting is in the `StateLogging` section, right after `Serilog`, not in it: `"StateLogging": { "IncludeStackTracingLevel": "Warning" }`. The name says it's about logging; it was `Custom` in `Serilog`, then `State`. State binds it to `StateLoggingSettings` and checks it at startup. `IncludeStackTracingLevel` (a `NoticeLevel`, default Warning): from this level up, a notice is logged with its stack trace.
- A key of our own in the `Serilog` section (such as `Custom`) gave the Visual Studio warning "Property name is not allowed by the schema" in `appsettings.json`. Source: Visual Studio, 4 Dec 2026. ⚠️ Probably the JSON schema for appsettings files allows only Serilog's own keys there; the schema wasn't read.

## How we log

- `PinNoticeHandler` logs every notice through `ILogger<PinNoticeHandler>`, with two `[LoggerMessage]` methods that take the logger from the primary constructor and the level as a parameter: `{Header}: {Message} (trace {TraceId}, activity {ActivityName})`, plus `\n{StackTrace}` from `IncludeStackTracingLevel` up. The notice's exception goes along as the log's exception.
- `NoticeLevel` becomes a `LogLevel` with `ToLogLevel()` in `State/Notices/NoticeLevelExtensions.cs`: the level with the same name, and Information for Success.
- The `[LoggerMessage]` source generator, from .NET 9, takes the logger from an `ILogger` primary constructor parameter; a field wins when both exist. A `LogLevel` parameter, with no level in the attribute, sets the level per call. The first `Exception` parameter is the log's exception. Unlike `LoggerMessage.Define`, it has no limit of six parameters. Source: https://learn.microsoft.com/en-us/dotnet/core/extensions/logging/source-generation, read 4 Dec 2026.
- Tests read the log through `FakeLogger<T>` (namespace `Microsoft.Extensions.Logging.Testing`) from `Microsoft.Extensions.Diagnostics.Testing` 11.0.1 (MIT): `LatestRecord` with `Level`, `Message` (the formatted text) and `Exception`. Source: https://www.nuget.org/packages/Microsoft.Extensions.Diagnostics.Testing and https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.logging.testing.fakelogger-1, read 4 Dec 2026.
