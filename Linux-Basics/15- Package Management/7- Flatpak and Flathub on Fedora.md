# Flatpak and Flathub on Fedora

In the previous lesson, you saw how universal package formats solve the problem of different Linux distributions shipping different `.rpm` / `.deb` formats and library versions. On Fedora, the primary universal format built right into the system is **Flatpak**.

---

## 1. How Flatpak Works (Sandboxing & Runtimes)

Traditional `.rpm` packages installed via `dnf` place their binaries and libraries directly across the FHS (`/usr/bin`, `/usr/lib`, `/etc`), sharing those files with the rest of the operating system.

**Flatpak** takes a different approach:
- **Sandboxing:** Every Flatpak app runs in an isolated environment (sandbox), separated from your core OS and other apps. By default, an app only gets access to the specific permissions it declares (such as your network, sound, or specific folders).
- **Shared Runtimes:** Instead of bundling an entire copy of every common library inside *each* app (which would waste huge amounts of disk space), Flatpak groups shared libraries into versioned **runtimes** (like the GNOME, KDE, or Freedesktop runtimes). Multiple Flatpak apps share the same runtime while staying completely isolated from your base Fedora system.

That explains *how* Flatpak runs safely on your machine—which leads to the next question: **where does `flatpak` actually download apps from?**

---

## 2. Flathub: The Main Flatpak Repository

Just as `dnf` reads `.repo` files to connect to online repositories, `flatpak` connects to **remotes** (Flatpak's term for repositories).

The largest and most widely used Flatpak remote is **Flathub** (`flathub.org`). Think of it as the central app store backend for Flatpak, hosting thousands of desktop applications—from browsers and chat apps to media players and developer tools—packaged and updated independently of your Fedora release cycle.

### Adding Flathub on Fedora
Fedora ships with `flatpak` pre-installed, along with its own filtered Flatpak remote. To add the full **Flathub** repository, run:

```bash
abdullah@fedora:~$ flatpak remote-add --if-not-exists flathub https://dl.flathub.org/repo/flathub.flatpakrepo
```

To confirm which remotes are currently configured on your system:

```bash
abdullah@fedora:~$ flatpak remotes
```

Once Flathub is connected, managing Flatpak apps feels very similar to using `dnf`.

---

## 3. Essential `flatpak` Commands

Notice that `flatpak` commands generally do **not** require `sudo` for day-to-day use—Flatpak handles permissions cleanly through polkit or per-user installs.

```text
┌────────────────────────────────────┬──────────────────────────────────────────────────┐
│ Command                            │ What It Does                                     │
├────────────────────────────────────┼──────────────────────────────────────────────────┤
│ flatpak search <keyword>           │ Searches configured remotes (e.g., Flathub).     │
│ flatpak install flathub <app-id>   │ Installs an app from Flathub.                    │
│ flatpak list                       │ Lists all installed Flatpak apps and runtimes.   │
│ flatpak run <app-id>               │ Launches an installed Flatpak app from the CLI.  │
│ flatpak update                     │ Updates all installed Flatpak apps and runtimes. │
│ flatpak uninstall <app-id>         │ Removes an installed Flatpak app.                │
│ flatpak uninstall --unused         │ Cleans up old runtimes no longer needed.         │
└────────────────────────────────────┴──────────────────────────────────────────────────┘
```

### Practical Example
Unlike `dnf`, where you type a short name like `tree`, Flatpak identifies every app with a **reverse-DNS App ID** (for example, `org.videolan.VLC` or `com.spotify.Client`) to prevent naming collisions across developers:

```bash
# 1. Search for VLC
abdullah@fedora:~$ flatpak search vlc

# 2. Install it from Flathub
abdullah@fedora:~$ flatpak install flathub org.videolan.VLC

# 3. Verify it is installed
abdullah@fedora:~$ flatpak list --app

# 4. Run it from the terminal (or launch it from your desktop menu)
abdullah@fedora:~$ flatpak run org.videolan.VLC

# 5. Update everything later
abdullah@fedora:~$ flatpak update

# 6. Remove the app and clean up unused runtimes
abdullah@fedora:~$ flatpak uninstall org.videolan.VLC
abdullah@fedora:~$ flatpak uninstall --unused
```

---

## 4. Other Universal Managers (Snap) & The "Universal" Misconception

You will often hear **Flatpak** associated with **Fedora** and **Snap** (maintained by Canonical) associated with **Ubuntu**. That naturally raises a fair question: *if each format is backed by a different distro ecosystem, how are they actually "universal"?*

- **"Universal"** means the **packaged app itself** is distro-agnostic. A single Flatpak or Snap build runs across almost any Linux distribution without being rebuilt into a separate `.rpm` or `.deb` for each one.
- Neither format is technically locked to one distro. You can install **Flatpak** on Ubuntu/Debian just as easily as you can install **Snap** (`sudo dnf install snapd`) on Fedora.
- The only reason Fedora defaults to **Flatpak** and Ubuntu defaults to **Snap** is **which tool comes pre-installed out of the box**—not a hard restriction on where the apps can run.

---

## Key Takeaways

- **Sandboxing & Runtimes:** Flatpak isolates apps from your base OS and shares common dependency *runtimes* between them so they don't conflict with Fedora's system libraries.
- **Flathub:** The main online remote (repository) for Flatpak apps, added with `flatpak remote-add`.
- **Reverse-DNS App IDs:** Flatpak uses unique IDs (like `org.videolan.VLC`) when installing, running, or uninstalling apps.
- **Truly Universal:** Both Flatpak and Snap work across Linux distributions; Fedora and Ubuntu simply differ in which one ships pre-installed.