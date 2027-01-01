# What Is Scheduling?

## 1. The Problem
A script automates **how** a task runs, but a human still has to decide **when** to run it. If you forget to run `./passwd_to_db_etl.sh`, the database goes stale. Manual triggering also breaks down once you need jobs to run at 3:00 AM, on weekends, or on ten different servers.

## 2. Core Idea
Scheduling separates the **task** (your script) from the **trigger** (what starts it). You register the script with an operating system scheduler, and the OS handles launching it automatically in the background without anyone opening a terminal.

## 3. Types of Automation Triggers

| Type | Trigger Source | Example |
| :--- | :--- | :--- |
| **On-demand** | A human | Running `./passwd_to_db_etl.sh` manually when you need it. |
| **Scheduled (Time-based)** | A clock or calendar | Syncing `/etc/passwd` to SQL Server every night at 2:00 AM. |
| **Event-driven** | A system change | Running the script only when `/etc/passwd` is modified. |

## 4. Common Linux Scheduling Tools (Big Picture)

| Tool | Best For | Key Characteristic |
| :--- | :--- | :--- |
| **`cron`** | Recurring time-based jobs | Classic, simple, available almost everywhere. |
| **`at`** | One-time future jobs | "Run this script once at 5:00 PM today." |
| **`systemd` timers** | Recurring jobs on modern Linux | Standard on Fedora/Ubuntu; better logging and control than `cron`. |
| **`systemd` path units** | File or directory changes | Event-driven trigger (e.g., react when a file changes). |
| **CI/CD / Orchestrators** | Team or multi-server workflows | Tools like GitHub Actions, Jenkins, or Airflow for larger systems. |

## 5. Real-World Examples
* **Backups:** Compress and copy a database dump to another drive every Sunday at 1:00 AM.
* **Cleanup:** Delete temporary log files older than 30 days once a week.
* **ETL Sync (our project):** Read `/etc/passwd` and update the database every night, or whenever a user is added or removed.
* **Health Checks:** Ping a local service every 5 minutes and restart it if it stopped responding.
* **One-off Maintenance:** Run a heavy system update at 3:00 AM tonight so it doesn't interrupt your work.

## 6. What Changes Without a Terminal
A script that works fine when you run it manually will typically break when scheduled unless you account for a missing interactive shell:

1. **No `sudo` password prompt:** Nobody is there to type a password, so interactive `sudo` calls hang or fail. Scheduled system jobs usually run directly as `root` (or use a passwordless `sudoers` rule).
2. **Minimal `PATH`:** Schedulers like `cron` run with a stripped-down `PATH` (often just `/usr/bin:/bin`). Commands may fail unless you use full paths (like `/usr/bin/docker`) or define `PATH` explicitly.
3. **Unknown working directory:** Do not assume the scheduler starts in your project folder. Use absolute paths for scripts and data files.
4. **No visible screen:** `echo` output disappears unless you redirect it to a log file or check the scheduler's logs (e.g., `journalctl`).

## 7. Quick Rule of Thumb
* **Need to run something once later?** Use `at`.
* **Want the simplest recurring schedule anywhere?** Use `cron`.
* **Working on modern Linux (like Fedora) and want built-in logs and reliability?** Use `systemd` timers.
* **Only want to run when a file changes?** Use a `systemd` path unit.