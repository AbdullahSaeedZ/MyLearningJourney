# Daemons, Services, `systemd`, and `systemctl`

When you install backend tools like databases (PostgreSQL, MySQL), web servers, SSH, or container engines (Docker, Podman), they don't run as normal terminal commands that block your prompt. They run continuously behind the scenes—waiting for requests, monitoring the system, or handling connections. Managing these background programs is a core part of everyday Linux administration.

---

## 1. Daemons vs. Services

> **Ask yourself:** When people say "daemon" versus "service," are they talking about two different kinds of programs?

In modern Linux, **daemon** and **service** refer to the same concept—a background process that runs without a user interface:
- **Daemon:** The classic Unix/Linux term for a long-running background process (historically named with a trailing `d`, like `sshd`, `httpd`, or `systemd`).
- **Service:** The modern term popularized by `systemd`, Windows, and cloud/container platforms.

In everyday Linux work today, people use the two terms interchangeably—especially when managing backend tools via `systemctl`.

---

## 2. `systemd` vs. `systemctl`

These two names are closely connected, but they are **not** the same thing:

```text
┌──────────────────────────────┬────────────────────────────────────────────────────────┐
│ Component                    │ Role                                                   │
├──────────────────────────────┼────────────────────────────────────────────────────────┤
│ systemd (PID 1)              │ The background system and service manager. It boots    │
│                              │ Linux, starts/stops services, monitors crashes, and    │
│                              │ handles system resources. You don't call it directly.  │
├──────────────────────────────┼────────────────────────────────────────────────────────┤
│ systemctl                    │ The command-line tool ("system control") you type to   │
│                              │ talk to systemd. It sends instructions (start, stop,   │
│                              │ status, enable) to systemd, which performs the work.   │
└──────────────────────────────┴────────────────────────────────────────────────────────┘
```

> **Simple Analogy:** Think of **`systemd`** as the engine running silently under the hood (`PID 1`), and **`systemctl`** as the dashboard buttons you press to control it.

---

## 3. What Is a Unit File?

In `systemd`, every resource it manages—most commonly a service—is defined by a plain-text configuration file called a **unit file** (for services, these files end in **`.service`**).

A unit file tells `systemd`:
- **What** the service is (its description and dependencies).
- **How** to run it (the exact command or script path).
- **When** to start it (for example, during normal multi-user boot).

### Where Unit Files Live
On modern `systemd` distributions like Fedora, `.service` unit files are stored in two main directories:
- **`/usr/lib/systemd/system/`** — Default unit files installed automatically by system packages (e.g., via `dnf`).
- **`/etc/systemd/system/`** — Custom or overridden unit files created by the administrator. Files here take priority over `/usr/lib/systemd/system/`.

---

## 4. Essential `systemctl` Commands

To manage backend services (databases, SSH, networking, containers), you use `systemctl <action> <service>`:

```text
┌───────────────────────────────────────┬─────────────────────────────────────────────────┐
│ Command                               │ What It Does                                    │
├───────────────────────────────────────┼─────────────────────────────────────────────────┤
│ systemctl status <service>            │ Shows whether it's running, PID, and recent     │
│                                       │ log lines (no sudo needed).                     │
│ sudo systemctl start <service>        │ Starts the service right now.                   │
│ sudo systemctl stop <service>         │ Stops the service right now.                    │
│ sudo systemctl restart <service>      │ Stops and starts the service (applies changes). │
│ sudo systemctl reload <service>       │ Reloads config files without dropping uptime.   │
│ sudo systemctl enable <service>       │ Configures it to start automatically on boot.   │
│ sudo systemctl disable <service>      │ Prevents it from starting automatically on boot.│
│ systemctl list-units --type=service   │ Lists currently loaded/active services.         │
└───────────────────────────────────────┴─────────────────────────────────────────────────┘
```

> **Key Distinction — `start/stop` vs. `enable/disable`:**
> - **`start` / `stop`** controls the service **right now** (in the current session).
> - **`enable` / `disable`** controls whether the service starts automatically **the next time Linux boots**.  
    > You can also combine both in one command: **`sudo systemctl enable --now <service>`**.

---

## 5. Custom Services: Wrapping Your Own Scripts

With `systemd`, you can run your own Bash scripts (or compiled programs) as managed services without putting any `start`/`stop` boilerplate inside the script itself.

1. **Write a simple script** (e.g., `/usr/local/bin/my-backup.sh`):
   ```bash
   #!/usr/bin/env bash
   echo "Backup ran at $(date)" >> /tmp/backup.log
   ```
   *(Make sure it is executable with `chmod +x /usr/local/bin/my-backup.sh`.)*

2. **Create a `.service` unit file** (`/etc/systemd/system/my-backup.service`):
   ```ini
   [Unit]
   Description=My Custom Backup Script

   [Service]
   Type=oneshot
   ExecStart=/usr/local/bin/my-backup.sh

   [Install]
   WantedBy=multi-user.target
   ```

3. **Reload `systemd` and control it with `systemctl`:**
   ```bash
   sudo systemctl daemon-reload
   sudo systemctl start my-backup.service
   systemctl status my-backup.service
   ```

---

## 6. Brief Note: The Legacy Approach (`/etc/init.d/` & SysVinit)

Before `systemd` became standard, older Linux distributions used **SysVinit**, where services were controlled by executable Bash scripts stored inside **`/etc/init.d/`**. You would manage them by running the script directly with an action argument (for example, `./ssh status` or `./ssh start`).

Modern distributions like Fedora generally do not ship with `/etc/init.d/`, because `systemd` and `systemctl` replaced it. However, you may still occasionally encounter `/etc/init.d/` scripts inside very old servers, legacy tutorials, or minimal containers that do not run `systemd`.

---

## Key Takeaways

- **Daemon vs. Service:** Both describe background programs with no UI; *service* is the standard term used today.
- **`systemd` vs. `systemctl`:** `systemd` (`PID 1`) is the background manager; `systemctl` is the CLI tool you use to control it.
- **Unit Files (`.service`):** Plain-text config files telling `systemd` what to run and when, stored in `/usr/lib/systemd/system/` (defaults) and `/etc/systemd/system/` (custom/overrides).
- **Runtime vs. Boot:** `start`/`stop` affects the service **right now**; `enable`/`disable` controls whether it starts **at boot**.