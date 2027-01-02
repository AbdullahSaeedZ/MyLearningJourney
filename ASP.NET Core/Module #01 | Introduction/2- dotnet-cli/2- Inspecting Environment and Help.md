# 2. Inspecting Environment and Help

> **Ask yourself:** If a project refuses to build on a new machine—or you forget the exact flag for a `dotnet` command—how do you figure out what's installed and what options you have without opening a browser?
> That's why `dotnet` ships with **environment inspection flags** and **context-aware `--help`**. Everything you need to diagnose your setup and look up syntax lives right in your terminal.

---

## Checking Your Environment

Before writing code, you often need to confirm which version of .NET is active and where it lives on disk.

### `dotnet --info`

Gives you the full diagnostic snapshot of your machine:

* The active **.NET SDK** version (the one currently compiling your code)
* Host OS, architecture (`linux-x64`, `win-x64`, `osx-arm64`), and RID (Runtime Identifier)
* All installed **SDKs** and their paths
* All installed **Runtimes** (`Microsoft.NETCore.App`, `Microsoft.AspNetCore.App`)

```bash
dotnet --info
```

### `dotnet --list-sdks`

When you only care about which SDKs are installed—without the extra noise—use `--list-sdks`.

```bash
dotnet --list-sdks
```

Example output:

```text
8.0.404 [/usr/share/dotnet/sdk]
9.0.100 [/usr/share/dotnet/sdk]
```

> **SDK vs. Runtime:** An **SDK** lets you *build* and *run* apps. A **Runtime** only lets you *run* already-built apps. You can have multiple versions installed side-by-side on the same machine.

```text
+-----------------------------------+
|            .NET SDK               |  <-- Compiles code, runs CLI commands,
|   +---------------------------+   |      AND includes the Runtime
|   |       .NET Runtime        |   |  <-- Executes compiled .dll apps
|   +---------------------------+   |
+-----------------------------------+
```

You can also list runtimes alone with:

```bash
dotnet --list-runtimes
```

---

## Context-Aware `--help`

You don't need to memorize every command and option. The `--help` (or `-h`) flag adapts to **where** you place it in the command.

```text
dotnet --help                         --> Lists all top-level commands (new, build, run...)
  |
  +-- dotnet new --help               --> Shows how to use `new` and its options
        |
        +-- dotnet new console --help --> Shows options ONLY for the `console` template
```

### Real Examples

```bash
# General overview of the CLI
dotnet --help

# Options for the `build` command
dotnet build --help

# Options specific to creating a Web API project
dotnet new webapi --help
```

Each level zooms in further, showing the exact flags, short aliases (like `-n` for `--name`), defaults, and valid values for that specific command or template.

---

## Quick Reference

| Command | Purpose |
| :--- | :--- |
| `dotnet --version` | Prints only the active SDK version number |
| `dotnet --info` | Full snapshot: active SDK, OS, all SDKs, all runtimes, paths |
| `dotnet --list-sdks` | Lists installed SDK versions and directories |
| `dotnet --list-runtimes` | Lists installed runtime versions and directories |
| `dotnet <cmd> --help` | Shows options and usage scoped to `<cmd>` |

---

## Key Takeaway

When something breaks in a .NET environment, run `dotnet --info` first. When you forget a flag, tack `--help` onto the exact command you're trying to run—it's faster than Googling and always matches the version installed on your machine.