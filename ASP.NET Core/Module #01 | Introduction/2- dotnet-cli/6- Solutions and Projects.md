# 6. Solutions and Projects

> **Ask yourself:** Imagine your app grows into 4 separate projects—a Web API, a Class Library, a Background Worker, and a Test project. If you want to build, restore, or open all of them together in Rider or from the terminal, would you really run `dotnet build` four separate times in four different folders?
> That's why **solutions (`.sln` / `.slnx`)** exist. A solution is simply a **container (or index)** that groups multiple related projects under one roof so you can manage, build, and test them with a single command.

---

## Core Idea: Project vs. Solution

People often confuse the two, so keep this distinction simple:

* A **Project (`.csproj`)** is a **single buildable unit**—it compiles into one `.dll` (a console app, a Web API, a class library, or a test suite).
* A **Solution (`.sln`)** is **just a map/list** of projects. It produces **zero** code or `.dll` files of its own. It only tells the CLI and your IDE: *"These projects belong together."*

Think of a `.csproj` as a **single book**, and a `.sln` as the **bookshelf** holding them together.

```text
MySystem/
├── MySystem.sln                 <-- The bookshelf (list of projects + build configs)
├── MyApi/
│   └── MyApi.csproj             <-- Project 1: Web API
├── MyCore/
│   └── MyCore.csproj            <-- Project 2: Shared Class Library
├── MyWorker/
│   └── MyWorker.csproj          <-- Project 3: Background Worker
└── MyApi.Tests/
    └── MyApi.Tests.csproj       <-- Project 4: Unit Tests
```

> **Important:** A solution does **not** automatically reference projects to each other. Putting `MyApi` and `MyCore` inside the same `.sln` only groups them visually and lets you build them together. If `MyApi` needs to use classes from `MyCore`, you still need a **project-to-project reference** (`dotnet add reference`).

---

## Creating a Solution

Run `dotnet new sln` in your root folder:

```bash
# Uses the current folder name for the solution file
dotnet new sln

# Or specify a custom name
dotnet new sln -n MySystem
```

This creates a single empty solution file (e.g., `MySystem.sln`).

---

## Adding Projects to a Solution

Once the solution exists, register your projects in it using `dotnet sln add`:

```bash
dotnet sln <SolutionFile> add <Project1.csproj> <Project2.csproj> ...
```

### Real Examples

```bash
# Add one project
dotnet sln MySystem.sln add MyApi/MyApi.csproj

# Add multiple projects at once
dotnet sln MySystem.sln add MyCore/MyCore.csproj MyWorker/MyWorker.csproj MyApi.Tests/MyApi.Tests.csproj

# If there's only one .sln in the folder, you can omit its name
dotnet sln add MyApi/MyApi.csproj
```

To see what's currently registered inside your solution:

```bash
dotnet sln list
```

To remove a project from the solution (this does **not** delete the project folder from disk):

```bash
dotnet sln remove MyWorker/MyWorker.csproj
```

---

## Why This Makes Life Easier

Once all projects are inside `MySystem.sln`, running commands from the root folder acts on **all** of them in the right dependency order:

```bash
dotnet restore   # Restores NuGet packages for every project in the solution
dotnet build     # Builds every project in the solution
dotnet test      # Finds and runs all test projects in the solution
```

---

## Quick Reference

| Command | Purpose |
| :--- | :--- |
| `dotnet new sln -n MySystem` | Creates a new empty solution file (`MySystem.sln`) |
| `dotnet sln MySystem.sln add <path>` | Registers one or more `.csproj` files in the solution |
| `dotnet sln list` | Lists all projects included in the solution |
| `dotnet sln remove <path>` | Unregisters a project from the solution (keeps files on disk) |
| `dotnet build` (at root) | Builds every project listed in the `.sln` |

---

## Key Takeaway

A **project** compiles code; a **solution** organizes projects. It's a lightweight index file that doesn't compile anything itself and doesn't replace `<ProjectReference>`—it just lets your IDE and the `.NET CLI` treat multiple projects as one workspace.