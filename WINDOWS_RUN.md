# Stationery Shop Manager - Windows Run Guide

This repo contains a WinForms desktop app built from the course syllabus plus a small console runner for local preview and testing.

## Requirements

- Windows 10 or Windows 11
- .NET SDK 10.0.x
- Visual Studio 2022 or newer with the .NET desktop development workload
- Git

## Project Targets

- `App.Core` - `net10.0`
- `App.Tests` - `net10.0`
- `App.Runner` - `net10.0`
- `App.WindowsApp` - `net8.0-windows` with WinForms enabled

## Install

1. Install the .NET SDK from Microsoft.
2. Install Visual Studio 2022.
3. During Visual Studio setup, enable the .NET desktop development workload.
4. Clone the repository.

```powershell
git clone <repo-url>
cd moon
```

## Verify Setup

Check the SDK version:

```powershell
dotnet --version
```

Restore dependencies:

```powershell
dotnet restore
```

## Test

Run the unit tests first:

```powershell
dotnet test App.Tests\App.Tests.csproj
```

Expected result:

- 2 tests pass
- no failures

## Windows App Build

Build the WinForms app:

```powershell
dotnet build App.WindowsApp\App.WindowsApp.csproj
```

If you want the full solution build:

```powershell
dotnet build StationeryShopManager.sln
```

## Run the Windows App

Start the WinForms desktop application:

```powershell
dotnet run --project App.WindowsApp\App.WindowsApp.csproj
```

## What the App Does

- Main shell with navigation panel
- Dashboard view with counts
- Products, Customers, and Orders views
- SQLite local persistence in the user profile folder

## Database Location

The database is created automatically at:

```text
%LOCALAPPDATA%\StationeryShopManager\app.db
```

## Local Preview on macOS

If you are still on macOS, use the console preview runner instead:

```bash
dotnet run --project App.Runner
```

That runner seeds SQLite and lets you list/add products, customers, and sample orders from the terminal.

## Troubleshooting

- If `dotnet test` fails with missing framework errors, install the matching .NET SDK version.
- If the WinForms app does not launch, confirm you are on Windows and have the desktop workload installed.
- If SQLite data looks stale, delete `%LOCALAPPDATA%\StationeryShopManager\app.db` and run again.
