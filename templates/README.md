# BIMSoftwareDev.Crystal.UI.Templates

Project template for a Revit plugin built on [Crystal.UI](https://github.com/BIMSoftwareDev/crystal.ui): a DockablePane clash-search plugin with theme sync to the Revit UI theme, Snackbar progress, a modeless results window and window-position persistence.

Install and generate:

```
dotnet new install BIMSoftwareDev.Crystal.UI.Templates
dotnet new crystal-revit-plugin -o MyPlugin
```

Variants: default Revit 2025/2026 (.NET 8), `--revit2024` (net48), `--revit2027` (.NET 10 API), `--net10` (.NET 10 project with the 2025/2026 API packages). Precedence when flags combine: `--revit2027`, then `--revit2024`, then `--net10`.

The generated `ClashScanService` is a stub returning simulated pairs - replace it with a real collect (see the generated README and docs/REVIT-PLUGIN.md in the library repository) before relying on any result. Failures are traced to a per-plugin log under `%LOCALAPPDATA%\<PluginAssemblyName>\clash-search.log`.

License: MIT (see LICENSE.txt in the package). The template package is not yet published to nuget.org; install from a source checkout of https://github.com/BIMSoftwareDev/crystal.ui until then.
