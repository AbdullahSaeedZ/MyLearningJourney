# 5. Adding References and Packages

In .NET, `dotnet add` and `dotnet remove` are the commands you use to manage what your project depends on. Instead of manually editing XML tags inside your `.csproj` file, these commands let you cleanly add or remove **project-to-project (P2P) references** and **NuGet packages** straight from the terminal.

---

## Core Idea

A project stays lightweight until you explicitly tell it what other code it depends on. You use `dotnet add` (and `dotnet remove`) to manage two types of dependencies:

```text
Your App (MyApp.csproj)
├── <ProjectReference>   --> Links to YOUR other project (e.g., a Class Library)
└── <PackageReference>   --> Links to a THIRD-PARTY library from NuGet (e.g., Humanizer)
```

Before running any command, you can inspect what `dotnet add` supports:

```bash
dotnet add --help
```

---

## Project-to-Project (P2P) References

When you split shared logic into a **Class Library** (for example, `MyLibrary.csproj`), your main app needs a reference to it so it can use its classes.

### Syntax

```bash
dotnet add <TargetProject.csproj> reference <LibraryProject.csproj>
```

Example:

```bash
dotnet add ./MyApp/MyApp.csproj reference ./MyLibrary/MyLibrary.csproj
```

*(If you're already inside `MyApp/`, you can omit `./MyApp/MyApp.csproj`.)*

### What Changes in `.csproj`

Open `MyApp.csproj` after running the command and you'll see a new `<ItemGroup>` added automatically:

```xml
<ItemGroup>
  <ProjectReference Include="..\MyLibrary\MyLibrary.csproj"/>
</ItemGroup>
```

When you build `MyApp`, MSBuild now knows to build `MyLibrary` first and copy its compiled `.dll` into `MyApp`'s `bin/` folder.

---

## NuGet Packages (`add package` & `remove package`)

NuGet is .NET's package manager. Instead of copying `.dll` files by hand, you tell the CLI which package to install from NuGet.org.

### Adding a Package

```bash
dotnet add package <PackageName> [--version <Version>]
```

Example using **Humanizer** (a popular library that turns dates/numbers into readable text like `"2 days ago"`):

```bash
# Installs the latest version
dotnet add package Humanizer

# Installs a specific version
dotnet add package Humanizer --version 2.14.1
```

This adds a `<PackageReference>` tag to your `.csproj` and triggers a restore:

```xml
<ItemGroup>
  <PackageReference Include="Humanizer" Version="2.14.1"/>
</ItemGroup>
```

### Removing a Package

To uninstall a package and strip its tag from your `.csproj`:

```bash
dotnet remove package Humanizer
```

---

## Quick Reference

| Command | Purpose |
| :--- | :--- |
| `dotnet add --help` | Shows all subcommands (`reference`, `package`) |
| `dotnet add <App.csproj> reference <Lib.csproj>` | Adds a `<ProjectReference>` between two of your projects |
| `dotnet add package <Name>` | Adds the latest NuGet package as a `<PackageReference>` |
| `dotnet add package <Name> --version <Ver>` | Installs a specific package version |
| `dotnet remove package <Name>` | Removes a NuGet package from `.csproj` |

---

## Key Takeaway

`dotnet add` and `dotnet remove` don't copy source code into your project—they simply edit `<ProjectReference>` and `<PackageReference>` XML tags inside your `.csproj`. MSBuild and NuGet handle the rest at restore/build time.