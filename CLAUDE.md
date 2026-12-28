# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

- Build: `dotnet build`
- Run: `dotnet run`

The project targets `net11.0`, so it needs the .NET 11 SDK. It has no test project and no linter configured.

## Structure

ProCounter is a single-file console app. [Program.cs](Program.cs) uses top-level statements and has no classes or namespaces. Nullable and implicit usings are on in [ProCounter.csproj](ProCounter.csproj).

Text data contain non-ASCII letters such as ø and Å, so keep [Program.cs](Program.cs) saved as UTF-8. `Console.OutputEncoding` is set to UTF-8 so these letters display correctly in the console.

This folder is not a git repository.
