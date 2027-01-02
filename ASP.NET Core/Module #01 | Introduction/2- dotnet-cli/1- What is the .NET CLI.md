# 1. What is the .NET CLI?

> **Ask yourself:** If Visual Studio and JetBrains Rider vanished tomorrow, how would you create, build, test, and run a .NET project—especially on a Linux server with no GUI?
> That's why the **.NET CLI** exists. Every button your IDE clicks is just a wrapper around this single command-line tool.

---

## Core Idea

The **.NET Command-Line Interface (CLI)** is a cross-platform toolset built into the .NET SDK. It is invoked with one entry-point command: `dotnet`.

Think of your IDE as the **dashboard** of a car and the .NET CLI as the **engine** underneath. You can drive using the buttons, or you can work with the engine directly.

```text
+-----------------------------------+
|  Your IDE (Rider / VS / VS Code)  |  <-- GUI buttons ("Build", "Run", "New Project")
+-----------------+-----------------+
                  |
                  | runs commands under the hood
                  v
+-----------------+-----------------+
|         .NET CLI (`dotnet`)       |  <-- Cross-platform (Windows, Linux, macOS)
+-----------------+-----------------+
                  |
                  v
+-----------------+-----------------+
|     MSBuild / Compiler / Runtime  |  <-- Restores, compiles, executes
+-----------------------------------+
```

---

## What You Can Do With It

Instead of memorizing separate tools for every task, `dotnet` groups the entire project lifecycle under one roof:

* **Scaffold** — Create projects and solutions from templates (`new`)
* **Manage dependencies** — Add, remove, and restore NuGet packages (`add package`, `restore`)
* **Build & run** — Compile source code and execute apps (`build`, `run`)
* **Test** — Execute automated unit and integration tests (`test`)
* **Publish** — Bundle your app and dependencies for deployment (`publish`)
* **Inspect & configure** — Check installed SDKs, runtimes, and tool versions (`--info`, `--list-sdks`)

---

## Command Structure

Every `dotnet` command follows the same predictable anatomy:

```text
dotnet  <command>  [argument]  [options]
  |         |          |           |
  |         |          |           +-- Flags that modify behavior (e.g., -n, -f, --no-restore)
  |         |          +-------------- What the command acts on (e.g., template name, project file)
  |         +------------------------- The action to perform (e.g., new, build, run, add)
  +----------------------------------- The CLI driver
```

### Real Examples

```bash
# 1. Command + Argument + Options
dotnet new console -n MyApp -f net8.0

# 2. Command + Argument
dotnet add package Newtonsoft.Json

# 3. Command + Option (acts on the current directory)
dotnet build --no-restore

# 4. Option only (acts on the CLI itself)
dotnet --info
```

### Notice the Pattern

* **Short options** use a single dash and one letter: `-n`, `-f`, `-o`
* **Long options** use double dashes and full words: `--name`, `--framework`, `--output`
* **No argument needed?** Many commands (`build`, `run`, `restore`, `test`) automatically look for a `.csproj` or `.sln` file in your current working directory.

---

## Key Takeaway

Learn the CLI once, and it works identically across Windows, Linux, macOS, Docker containers, and CI/CD pipelines. IDEs are convenient, but `dotnet` is what actually does the work.