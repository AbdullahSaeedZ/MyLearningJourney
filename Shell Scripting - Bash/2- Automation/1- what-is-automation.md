# What Is Automation (in Bash)?

Automation is writing a script that sets up an environment, verifies everything is ready, and executes a repeatable task without manual intervention.

**C# mental model:** Instead of compiling a standalone app that talks to libraries, a Bash automation script orchestrates existing system tools (`curl`, `docker`, `systemctl`, `mysql`) in sequence, checking each tool's exit code before moving on.

---

## Anatomy of an Automation Script

Most real-world automation scripts follow the same four-stage pipeline:

1. **Pre-flight Checks (Environment & Dependencies)**
   Verify the machine has what the script needs before changing anything (required commands, permissions, OS/distro, running services, input files).
2. **Provisioning / Remediation (Fix What's Missing)**
   If a dependency is missing or stopped, install or start it using the right command for the current environment.
3. **Core Execution (The Actual Job)**
   Run the real workload (e.g., an **ETL** job: **E**xtract data → **T**ransform it → **L**oad it into a database).
4. **Cleanup & Reporting**
   Remove temporary files (like downloaded installer scripts), log what happened, and exit with a clear status code (`0` for success, non-zero for failure).

---

## Core Concepts to Know Upfront

* **Portability ("Universal" Scripts):** Never assume every machine runs the same distro or already has your tools installed. Inspect the environment first (for example, checking `/etc/os-release` to pick `apt` vs `dnf`, and using `command -v` to check if a binary exists).
* **Idempotency:** A good automation script should be safe to run multiple times. If Docker is already installed, skip installing it. If a service is already running, leave it running. Re-running the script should converge to the same state without breaking things or duplicating work.
* **Guard Clauses & Fail-Fast:** Check prerequisites at the top and stop immediately if something critical cannot be resolved (`exit 1`, or `set -e` for strict mode). You do not want step 4 running if step 2 failed.
* **Output Control (Stdout vs Stderr):** Keep user-facing output clean. Discard noisy command output when you only care about the exit code (e.g., `command -v docker &> /dev/null`), and print clear status messages explaining what the script is doing.
* **Privilege Awareness:** Know which steps require `sudo` (installing packages, managing system services) and which do not. Avoid running the entire script as root unless necessary.
