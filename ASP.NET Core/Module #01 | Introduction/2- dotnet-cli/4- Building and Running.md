# 4. Building and Running

> **Ask yourself:** Computers don't understand C# directly—so how does your `.cs` code actually turn into something the .NET Runtime can execute?
> That's why `dotnet build` exists. It hands your project over to the build engine (**MSBuild**) and the C# compiler, turning your source code into runnable binaries (`.dll` files).

---

## Core Idea

When you run `dotnet build` inside a project folder, the CLI does three main things under the hood:

1. **Restore** — Ensures all required NuGet packages are downloaded and listed in `obj/`.
2. **Compile** — Reads your `.csproj` rules via **MSBuild** and compiles your `.cs` files into IL (Intermediate Language) inside a `.dll`.
3. **Output** — Copies the final, runnable build **artifacts** into the `bin/` folder.

> **What is an artifact?**
> Simply put: the **finished output files** of a build (your `.dll`, launcher binary, dependency libraries, and config files). Because they are already compiled, they can be executed or deployed directly without recompiling your source code.

```text
MyApp/ (Source)                     MyApp/bin/Debug/net9.0/ (Artifacts)
+---------------------+             +--------------------------------+
| MyApp.csproj        |  dotnet     | MyApp.dll   <-- Your compiled  |
| Program.cs          |  build      | MyApp.exe*      app & entry    |
| obj/ (scratch work) | ----------> | MyApp.deps.json                |
+---------------------+             | MyApp.runtimeconfig.json       |
                                    | (referenced libraries)         |
                                    +--------------------------------+
*On Linux/macOS, the native launcher is named `MyApp` (no .exe).
```

---

## Why Two Files? (`.dll` + Native Launcher)

In older, Windows-only **.NET Framework (4.7 / 4.8)**, a console app compiled into a **single `.exe`** that held both the compiled IL code and the Windows startup logic.

Because **.NET Core / modern .NET** is cross-platform and Linux/macOS don't use `.exe`, .NET splits the output into two key files:

1. **`MyApp.dll`** — Your actual compiled, OS-agnostic application code (IL).
2. **`MyApp` / `MyApp.exe` (the *AppHost*)** — A tiny OS-specific native launcher. When you run it, it boots the .NET Runtime and tells it to execute `MyApp.dll`.

```text
.NET Framework (Windows-only):
  [ MyApp.exe ]  (IL code + Windows launcher in one file)

Modern .NET (Cross-platform):
  [ MyApp / MyApp.exe ]  ---finds runtime & loads--->  [ MyApp.dll ]
     (AppHost launcher)                                 (Your code)
```

> **Optional launcher:** If you run `dotnet MyApp.dll` directly, the `dotnet` CLI itself acts as the host—so the AppHost file is only needed when you want to launch the app directly (like `./MyApp`).

---

## The `.csproj` / `.sln` Requirement

If you run `dotnet build` in a random empty folder, it **fails immediately**.

There **has to be** a `.csproj` (project file) or `.sln` (solution file) in the current directory—unless you explicitly pass a path to one. Why? Because the CLI needs the build instructions: which SDK to use, which .NET version to target, which packages to link, and what output type to produce. Without that file, MSBuild has no recipe to follow.

```bash
# Works when inside MyApp/ (contains MyApp.csproj)
dotnet build

# Works from anywhere by pointing directly to the project file
dotnet build ./MyApp/MyApp.csproj
```

---

## `obj/` vs. `bin/`

Both folders are auto-generated and should **not** be committed to Git, but they serve completely different roles:

| Folder | Role | Contents |
| :--- | :--- | :--- |
| `obj/` | **Intermediate scratchpad** | NuGet restore graphs (`project.assets.json`), temporary compiled chunks, build cache. |
| `bin/` | **Final build artifacts** | The compiled `.dll`, AppHost launcher, runtime config JSONs, and dependency libraries ready to run. |

### Changing the Output Folder (`--output` / `-o`)

By default, artifacts land in `bin/<Configuration>/<TargetFramework>/` (for example, `bin/Debug/net9.0/`). You can redirect where those build artifacts go using `--output` (or `-o`):

```bash
dotnet build --output ./out
```

---

## Running Your App

Once built, you have two ways to execute your console app:

### 1. Run the Compiled `.dll` Directly (or the AppHost)

Pass the path of your `.dll` to `dotnet`, or execute the native AppHost launcher directly. Both skip building and jump straight to execution via the .NET Runtime:

```bash
# Via the dotnet host
dotnet bin/Debug/net9.0/MyApp.dll

# Via the native AppHost launcher (Linux/macOS)
./bin/Debug/net9.0/MyApp
```

### 2. Use `dotnet run` (Build + Run in One Step)

Instead of running `dotnet build` and then hunting down the `.dll`, you can run:

```bash
dotnet run
```

`dotnet run` **implicitly builds** your project first (only recompiling what changed), then immediately executes the output. It's a shortcut for your daily development loop.

```text
Manual flow:    dotnet build  --->  dotnet bin/Debug/net9.0/MyApp.dll
Shortcut flow:  dotnet run    --->  (builds automatically + runs)
```

---

## Quick Reference

| Command | What It Does |
| :--- | :--- |
| `dotnet build` | Restores and compiles the project in the current folder |
| `dotnet build -o <path>` | Builds and writes output artifacts to a custom directory |
| `dotnet <App>.dll` | Executes an already-compiled `.dll` directly |
| `./<App>` | Executes the native AppHost launcher, which loads `<App>.dll` |
| `dotnet run` | Implicitly builds (if needed) and runs the project |

---

## Key Takeaway

`dotnet build` requires a `.csproj` or `.sln` because that file holds the build recipe. It uses `obj/` as a workbench and drops the finished **artifacts** into `bin/`—splitting your cross-platform code (`MyApp.dll`) from the OS-specific **AppHost** launcher (`MyApp` / `MyApp.exe`). During development, `dotnet run` handles building and launching in one command; when deploying, you execute the `.dll` or the AppHost directly.