# Updating, Upgrading, Searching, and Removing Packages (`dnf`)

In the previous lesson, you saw how `dnf install` reads `/etc/yum.repos.d/`, reaches your repositories, resolves dependencies, and installs software cleanly. Installing a package is only the start, though—once software is on your machine, you need to keep it up to date, discover new tools, and remove packages you no longer need.

---

## 1. Checking for Updates (Metadata Refresh)

Over time, developers release bug fixes, security patches, and newer versions of the software sitting inside your repositories. Your machine does not know about those newer versions until `dnf` checks the repos and compares them against what you currently have installed.

To refresh the local repo index (metadata) and see which installed packages have newer versions available, run:

```bash
abdullah@fedora:~$ sudo dnf check-update
```

This command does **not** install or change anything yet. It simply downloads the latest version lists from your enabled repos, compares them to your installed packages, and prints a list of everything that has an available update.

> **Tip:** `dnf` refreshes repo metadata automatically when needed (based on its cache timer), so you can also force a cache refresh at any time with **`sudo dnf makecache`**.

Once you can see that newer versions are waiting in the repos, the next step is actually installing them.

---

## 2. Upgrading Installed Packages (`dnf upgrade`)

To download and install the newer versions of all outdated packages on your system, run:

```bash
abdullah@fedora:~$ sudo dnf upgrade
```

`dnf` will show you the exact list of packages to upgrade, any new dependencies those versions require, and the total download size—then ask for your confirmation before making changes.

You can also upgrade a **single package** instead of the entire system:

```bash
abdullah@fedora:~$ sudo dnf upgrade firefox
```

### A Note on `upgrade` vs. `update` (and Full Upgrades)
- On modern Fedora, **`dnf upgrade`** and **`dnf update`** do the exact same thing (`update` is just a deprecated alias kept for habit).
- In some Linux ecosystems, a distinction is made between a *standard upgrade* (only upgrading packages without removing conflicting ones) and a *full upgrade* (allowing the manager to remove or swap conflicting packages to satisfy major dependency changes). On Fedora, **`dnf upgrade`** handles standard system upgrades cleanly—and if a package swap or removal is required to resolve a dependency shift, `dnf` reports it clearly in the transaction summary before you confirm.

Now that you know how to keep existing software current, what if you want to find *new* software—without already knowing its exact package name?

---

## 3. Searching Repositories (`dnf search`)

Instead of opening a browser to guess a package name, you can ask `dnf` to search the metadata index downloaded from every repo in `/etc/yum.repos.d/`:

```bash
abdullah@fedora:~$ dnf search <keyword>
```

For example, searching for a terminal-based system monitor:

```bash
abdullah@fedora:~$ dnf search btop
```

`dnf` scans package names and short summaries and returns every matching result from your configured repos.

### Checking Whether a Package Is Already Installed
Unlike some package managers that label installed items inline inside `search` output, `dnf` gives you a quick, dedicated check:

```bash
# Check if a specific package is installed
abdullah@fedora:~$ dnf list --installed tree

# View full details (version, repo, size, description) before or after installing
abdullah@fedora:~$ dnf info tree
```

Once you are done with a package and no longer need it on your system, the final step in its lifecycle is removing it cleanly.

---

## 4. Removing Packages (`dnf remove`)

To uninstall a package that you no longer use:

```bash
abdullah@fedora:~$ sudo dnf remove tree
```

When you remove a package with `dnf`, it does more than delete the main executable—it also checks which **automatically installed dependencies** are no longer needed by any other package on your system and removes them cleanly as well.

> **Cleanup Tip:** If leftover unused dependencies ever remain on your system after a series of installs and removals, you can clean them up with **`sudo dnf autoremove`**.

---

## Quick Reference Summary

```text
┌────────────────────────────────────┬──────────────────────────────────────────────────┐
│ Command                            │ What It Does                                     │
├────────────────────────────────────┼──────────────────────────────────────────────────┤
│ sudo dnf install <pkg>             │ Installs a package and its dependencies.         │
│ sudo dnf check-update              │ Refreshes repo data and lists available updates. │
│ sudo dnf upgrade                   │ Upgrades all outdated packages on the system.    │
│ sudo dnf upgrade <pkg>             │ Upgrades one specific package.                   │
│ dnf search <keyword>               │ Searches configured repos by name/description.   │
│ dnf info <pkg>                     │ Shows version, size, repo, and description.      │
│ dnf list --installed <pkg>         │ Checks if a package is currently installed.      │
│ sudo dnf remove <pkg>              │ Uninstalls a package and unused dependencies.    │
└────────────────────────────────────┴──────────────────────────────────────────────────┘
```

---

## Key Takeaways

- **Check, Then Upgrade:** `sudo dnf check-update` compares your installed versions against the repos without changing anything; `sudo dnf upgrade` actually installs the newer versions.
- **Searching & Inspecting:** `dnf search <keyword>` searches your repo metadata by name and summary, while `dnf info` and `dnf list --installed` tell you exact details and install status.
- **Clean Removal:** `sudo dnf remove <pkg>` uninstalls the package along with dependencies that nothing else needs.