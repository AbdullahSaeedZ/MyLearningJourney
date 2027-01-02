# 3. Creating Projects

> **Ask yourself:** Every .NET project needs a project file, boilerplate entry code, and the right XML configuration—would you really want to hand-write all of that from scratch every time you start a new app?
> That's why `dotnet new` exists. It scaffolds ready-to-run projects from built-in templates so you can start writing real code in seconds.

---

## Discovering Templates

Before creating a project, you need to know which template short name to pass. Run:

```bash
dotnet new list
```

This prints a table of all installed templates—each with a **Short Name** (what you type), supported **Language**, and **Tags**. Common ones you'll use:

| Short Name | What It Creates |
| :--- | :--- |
| `console` | Command-line console app |
| `classlib` | Reusable class library (`.dll`) |
| `webapi` | ASP.NET Core Web API |
| `xunit` / `nunit` | Unit test project |
| `sln` | Empty solution file |

---

## Creating a Project

The basic pattern is:

```text
dotnet new  <template>  [options]
```

To create a console app:

```bash
dotnet new console -n MyApp -f net9.0 -lang C#
```

### Key Options

| Short | Long | Purpose |
| :--- | :--- | :--- |
| `-n` | `--name` | Sets the project name (and folder/file name). Defaults to the current folder name. |
| `-f` | `--framework` | Picks the Target Framework Moniker (TFM), e.g., `net8.0`, `net9.0`. |
| `-lang` | `--language` | Picks the language (`C#`, `F#`, or `VB`). Defaults to `C#`. |
| `-o` | `--output` | Specifies where to place the generated files. |

> **Tip:** If you omit `-o`, `dotnet new console -n MyApp` automatically creates a `MyApp/` subfolder and puts everything inside it. Run `dotnet new console --help` anytime to see every option for that template.

---

## What Gets Generated

Running `dotnet new console -n MyApp` creates a minimal, clean folder structure:

```text
MyApp/
├── MyApp.csproj      <-- Project recipe (SDK, target framework, settings, packages)
├── Program.cs        <-- Entry point (your actual C# code)
└── obj/              <-- Auto-generated intermediate build & restore files
    ├── MyApp.csproj.nuget.dgspec.json
    ├── project.assets.json
    └── ...
```

### 1. `MyApp.csproj`

An XML file that tells MSBuild *how* to build your project:

> **Note:** This XML file is read by **MSBuild** (the engine that actually compiles your project). We'll cover what MSBuild does and how building works in detail in **Lesson 4: Building and Running**.


```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net9.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

* `Sdk="Microsoft.NET.Sdk"` — Standard SDK for console apps and class libraries (Web APIs use `Microsoft.NET.Sdk.Web`).
* `<OutputType>Exe</OutputType>` — Produces a runnable app (omitted in class libraries).
* `<TargetFramework>` — Which .NET version this project targets.
* `<ImplicitUsings>` & `<Nullable>` — Enables common `using` statements automatically and turns on nullable reference type warnings.

### 2. `Program.cs`

Your application's entry point. Modern .NET templates use **top-level statements**, so there's no boilerplate `Main` method:

```csharp
// See https://aka.ms/new-console-template
Console.WriteLine("Hello, World!");
```

### 3. `obj/`

Immediately after creating the project, `dotnet new` silently runs `dotnet restore` behind the scenes. That generates the `obj/` folder, which holds NuGet restore metadata and intermediate files used during compilation.

* **Never edit** anything inside `obj/` by hand.
* **Never commit** `obj/` to Git—any machine can regenerate it with `dotnet restore` or `dotnet build`.

---

## Key Takeaway

`dotnet new list` shows what you can build, `dotnet new <template> -n <Name> -f <TFM>` generates it, and the only two files you normally touch are `.csproj` (configuration) and `Program.cs` (code). Everything in `obj/` is generated scratch work.