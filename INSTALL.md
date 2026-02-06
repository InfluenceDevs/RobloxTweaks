# RobloxTweaks — Installation & Build Guide

This repository contains two Windows WPF utilities: `RobloxFPSOptimizer` and `RobloxNetworkOptimizer`.

## Quick summary

- Target framework: `net10.0-windows` (check each `.csproj`).
- Supported platforms: Windows 10/11 or later.
- Recommended: install matching .NET SDK and Visual Studio for editing/packaging.

## Prerequisites

- .NET SDK that supports `net10.0-windows` — install from https://dotnet.microsoft.com.
- (Optional) Visual Studio with ".NET desktop development" workload for debugging and packaging.
- (Optional) WiX Toolset to build MSI installers (`*.wxs`).

## Clone

```powershell
git clone https://github.com/InfluenceDevs/RobloxTweaks.git
cd RobloxTweaks
```

## Build (local / command-line)

Build both projects in Release configuration:

```powershell
dotnet build .\RobloxFPSOptimizer\RobloxFPSOptimizer.csproj -c Release
dotnet build .\RobloxNetworkOptimizer\RobloxNetworkOptimizer.csproj -c Release
```

Publish self-contained release (optional):

```powershell
dotnet publish .\RobloxFPSOptimizer\RobloxFPSOptimizer.csproj -c Release -r win-x64 --self-contained false /p:PublishSingleFile=false
dotnet publish .\RobloxNetworkOptimizer\RobloxNetworkOptimizer.csproj -c Release -r win-x64 --self-contained false /p:PublishSingleFile=false
```

Output locations:

- `bin\Release\net10.0-windows\` (build)
- `bin\Release\net10.0-windows\publish\` (publish)

## Run (developer)

Run with `dotnet run` during development:

```powershell
dotnet run --project .\RobloxFPSOptimizer\RobloxFPSOptimizer.csproj
dotnet run --project .\RobloxNetworkOptimizer\RobloxNetworkOptimizer.csproj
```

Or run the produced executable from the `bin\Release\net10.0-windows` folder.

## Installer (WiX)

If you want an MSI installer, the repository includes `.wxs` sources. Install WiX and follow the tool's docs for your installed version.

WiX v4 (example):

```powershell
# Example: build WiX project (adjust names/paths to match your files)
wix build -o output\RobloxFPSOptimizer.msi RobloxFPSOptimizer.wxs
```

WiX v3 (example):

```powershell
# candle RobloxFPSOptimizer.wxs
# light -out RobloxFPSOptimizer.msi RobloxFPSOptimizer.wixobj
```

## CI (GitHub Actions)

This repository includes a basic GitHub Actions workflow that builds both projects on push and uploads build artifacts. See `.github/workflows/build.yml`.

## Troubleshooting

- Check installed SDKs:

```powershell
dotnet --list-sdks
```

- If the SDK for `net10.0-windows` is missing, install the appropriate preview or stable SDK from https://dotnet.microsoft.com.

## Git / pushing changes

- Recommended workflow:

```powershell
git checkout -b feature/your-change
git add -A
git commit -m "feat: describe change"
git push origin feature/your-change
```

- To push the current repo to `origin/main` (first-time):

```powershell
git remote add origin https://github.com/InfluenceDevs/RobloxTweaks.git   # only if not set
git branch -M main
git push -u origin main
```

If push fails due to authentication, configure a Personal Access Token (PAT) or SSH key.

---

If you'd like, I can also create a release package and upload a prebuilt installer. Tell me which project to package first.

# RobloxTweaks — Installation Guide

This repository contains two Windows WPF utilities: `RobloxFPSOptimizer` and `RobloxNetworkOptimizer`.

## Prerequisites

- Windows 10/11 or later
- Install the .NET SDK that matches the projects' TargetFramework: `net10.0-windows` (install the latest .NET SDK from https://dotnet.microsoft.com).
- (Optional) Visual Studio 2022/2023/2025 with the "Desktop development with C++" and ".NET desktop development" workloads for editing and packaging.
- (Optional) WiX Toolset if you want to build the installer (`.wxs`) files.

## Clone the repository

```powershell
git clone https://github.com/InfluenceDevs/RobloxTweaks.git
cd RobloxTweaks
```

If you're working from an existing local copy, make sure you are on `main` and up to date:

```powershell
git checkout main
git pull origin main
```

## Build (command line)

From the repository root you can build each project with the `dotnet` CLI. Example (Release configuration):

```powershell
dotnet build .\RobloxFPSOptimizer\RobloxFPSOptimizer.csproj -c Release
dotnet build .\RobloxNetworkOptimizer\RobloxNetworkOptimizer.csproj -c Release
```

Binaries will be created under `bin\Release\net10.0-windows\` in each project folder.

## Run (developer)

- To quickly run a project during development:

```powershell
dotnet run --project .\RobloxFPSOptimizer\RobloxFPSOptimizer.csproj
dotnet run --project .\RobloxNetworkOptimizer\RobloxNetworkOptimizer.csproj
```

- Or launch the produced executable from the appropriate `bin\Release\net10.0-windows` folder.

## Build the installer (optional)

The repository includes WiX sources (`*.wxs`) for building installers. Install the WiX Toolset, then either use Visual Studio's installer support or the WiX CLI (`candle`/`light` for WiX v3, or `wix build`/`wix link` for WiX v4). Exact commands depend on the WiX version used.

Example (WiX v4 style):

```powershell
# build the project with msbuild (or use Visual Studio)
msbuild /t:Build /p:Configuration=Release RobloxFPSOptimizer.wxs
```

If you need help building the installer for a specific WiX version, open an issue or request steps and include which WiX version you have installed.

## Troubleshooting

- Verify installed SDKs with:

```powershell
dotnet --list-sdks
```

- If `dotnet build` fails, ensure the installed SDK satisfies `net10.0-windows`. If not, install the required SDK from https://dotnet.microsoft.com.

## Contributing / Pushing changes

- Make your changes on a feature branch and open a pull request against `main`.
- To push local commits to the GitHub repository:

```powershell
git add -A
git commit -m "Add: installation guide"
git remote add origin https://github.com/InfluenceDevs/RobloxTweaks.git   # only if not already set
git branch -M main
git push -u origin main
```

If `git push` fails due to authentication, configure your Git credentials (personal access token or SSH key) in your environment and try again.

---

If you'd like, I can: commit this file to the local repo and attempt to push it to `https://github.com/InfluenceDevs/RobloxTweaks.git` for you. Reply `push` to continue with the push attempt.
