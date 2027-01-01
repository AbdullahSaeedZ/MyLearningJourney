# How to Structure Automation Scripts

When building an automated task, the right structure usually depends on the size of the job.

## Way 1: Single File with Functions (Small to Medium Tasks)

When the entire job fits comfortably in one file (roughly under 150–200 lines), keep everything inside a single script. Organize each responsibility into its own function, and coordinate them from a `main` function at the bottom.

**C# mental model:** This is like keeping everything in `Program.cs`, writing small `static` helper methods (`CheckDependencies()`, `SetupEnvironment()`, `RunJob()`), and calling them in order from `Main(string[] args)`.

### Minimal Single-File Template

```bash
#!/usr/bin/env bash
set -euo pipefail

# --- 1. Configuration / Constants ---
readonly SOURCE_FILE="/etc/passwd"

# --- 2. Pre-flight Checks ---
check_dependencies() {
    echo "Checking dependencies..."
}

# --- 3. Provisioning / Setup ---
setup_environment() {
    echo "Setting up environment..."
}

# --- 4. Core Job ---
run_job() {
    echo "Running main task against $SOURCE_FILE..."
}

# --- 5. Cleanup ---
cleanup() {
    echo "Cleaning up temporary files..."
}

# --- Entry Point ---
main() {
    check_dependencies
    setup_environment
    run_job
    cleanup
}

main "$@"
```

* `set -euo pipefail` makes the script fail fast on errors, undefined variables, and broken pipes.
* `main "$@"` passes all CLI arguments into your entry point and gives you one place to read the entire workflow top-to-bottom.

---

## Way 2: Multiple Script Files (Larger Tasks)

When a script grows large, handles multiple tools, or has logic you want to reuse across different projects, split it into multiple script files. This applies **separation of concerns** at the file level.

**Example layout:**

```text
etl-project/
├── main.sh                 # Entry point / orchestrator
├── lib/
│   ├── checks.sh           # Reusable helper functions (command/service checks)
│   └── install.sh          # Distro detection & installation functions
└── tasks/
    └── run_etl.sh          # The actual ETL workload
```

There are two ways `main.sh` can use those other files:

* **`source ./lib/checks.sh`** *(or `. ./lib/checks.sh`)*:
  Loads the file's functions and variables directly into the **current** shell process.
  **C# mental model:** Like splitting helper methods into separate `.cs` files/classes inside the same project so `Main` can call them directly.
* **`./tasks/run_etl.sh`**:
  Executes the file as a **separate child process** with its own isolated variables and its own exit code (`$?`).
  **C# mental model:** Like launching another console executable from your main program and checking its exit code.

**Example `main.sh`:**

```bash
#!/usr/bin/env bash
set -euo pipefail

# Load reusable helper functions into this shell
source ./lib/checks.sh
source ./lib/install.sh

main() {
    check_dependencies
    ensure_docker_running
    ensure_mysql_running

    # Execute the ETL step as its own script
    ./tasks/run_etl.sh
}

main "$@"
```

---

## Third Pattern: Downloading & Executing External Scripts

Sometimes your script does not write the setup logic itself—instead, it downloads an official installer script from a URL or repository and executes it immediately from inside your main script.

For example, installing Docker using Docker's official convenience script:

```bash
curl -fsSL https://get.docker.com -o get-docker.sh
sudo sh get-docker.sh
rm -f get-docker.sh
```

**C# mental model:** Like calling a third-party package or official CLI installer instead of re-implementing complex OS detection and installation steps yourself.

**Practical notes:**
* Only download and execute scripts from trusted, official sources.
* Clean up the downloaded file afterward (`rm -f get-docker.sh`) so your script does not leave leftover files behind.

---


# How to Evaluate: Single File vs. Multiple Files

Look at these four criteria when deciding whether to keep an automation script in one file or split it into multiple files:

1. **Estimated Line Count:** Scripts around 80–150 lines total are usually easy to read and scroll through in a single file. Once a script climbs past ~250–300 lines, splitting it typically starts paying off.


2. **Reuse Across Other Projects:** If helper functions (such as distro detection or Docker checks) are only used inside one script, keep them there. If you later build multiple automation scripts that all need the same helpers, that is the moment to extract them into a shared `lib/checks.sh` and load them with `source`.


3. **Independent Execution:** If a step needs to run on its own schedule (e.g., setup runs once, while ETL runs every night via `cron`), split that step into its own executable file (like `run_etl.sh`). If the entire script is meant to run as one linear flow, keep it together.


4. **Testing & Debugging Friction:** In Bash, splitting early adds path headaches (`source ./lib/checks.sh` breaks if someone runs the script from a different working directory unless you resolve `dirname "$0"`), plus extra boilerplate for permissions and shared variables.

## Formal Reference

The **Google Shell Style Guide** recommends organizing shell scripts into clean functions (including a `main` function) for readability and keeping small-to-medium automation scripts self-contained rather than over-fragmenting them into multiple files early.

---

## Summary: Which Approach to Pick?

| Scenario | Approach | How Files Connect |
| :--- | :--- | :--- |
| Small/medium task | Single file with helper functions | Called inside `main "$@"` |
| Large multi-tool task | Multiple script files | `source` (shared helpers) or `./script.sh` (separate step) |
| Installing a complex tool | External official script | Download with `curl`, run with `sh`, then remove |

