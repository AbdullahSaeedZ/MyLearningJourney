# High-Level Package Management (`dnf`) and Repositories

In the previous lesson, you saw how low-level tools like `rpm` work on individual `.rpm` files sitting on your disk. That approach works, but it leaves all the heavy lifting to you—finding download links, checking versions, and hunting down missing libraries one by one.

To solve that, Fedora provides **`dnf`** (Dandified YUM), a high-level package manager that automates installing, updating, and resolving dependencies.

---

## 1. Installing a Package with `dnf`

With `dnf`, installing software no longer requires a web browser or `wget`. You simply tell `dnf` the name of the package you want:

```bash
abdullah@fedora:~$ sudo dnf install tree
```

When you run that command, `dnf` handles the entire workflow for you:
1. Finds the latest compatible version of `tree`.
2. Checks which shared libraries (dependencies) are missing on your system.
3. Shows a transaction summary (packages to install, dependencies, download size, and disk size) and asks for confirmation (`Is this ok [y/N]:`).
4. Downloads the `.rpm` files, verifies their cryptographic signatures, and hands them off to `rpm` to install cleanly into the FHS.

> **Tip:** Add **`-y`** (`sudo dnf install -y tree`) if you want `dnf` to skip the confirmation prompt.

That raises an obvious question: **you only typed `tree`—you didn't give `dnf` a URL. How did `dnf` know where on the internet to find `tree` and all of its dependencies?**

---

## 2. What Is a Repository (**Repo**)?

Instead of searching random websites across the internet, `dnf` looks inside **repositories** (commonly shortened to **repos**).

A **repository** is a central, trusted web server that hosts thousands of pre-built `.rpm` packages along with a searchable metadata index listing every package's version, checksum, and required dependencies. You can think of a repo as the backend of an app store built for your terminal.

Using repos gives you three big advantages over downloading `.rpm` files manually:
- **Trust & Security:** Every package is signed with a cryptographic (GPG) key so `dnf` can verify it hasn't been tampered with.
- **Automatic Dependencies:** The repo's metadata tells `dnf` every library a package needs before it downloads anything.
- **Multiple Versions:** If the same software exists in more than one repo (for example, an official Fedora repo and a third-party repo), `dnf` can compare versions and pick the highest-priority one—or let you specify which version to install.

Knowing that repos live on web servers leads to the next question: **how does `dnf` actually know the web addresses (URLs) of those repos?**

---

## 3. Where `dnf` Finds Repo Links (`/etc/yum.repos.d/`)

Fedora does not hardcode repository URLs inside the `dnf` program itself. Instead, every time `dnf` needs to reach a repo on the web, it reads a folder of plain-text **`.repo`** files located at:

```text
/etc/yum.repos.d/
```

Each `.repo` file inside this directory contains the web address (or mirror list) of a specific repository, along with settings telling `dnf` whether that repo is turned on and whether to verify GPG signatures.

If you look inside `/etc/yum.repos.d/`, you will see Fedora's default repos:

```bash
abdullah@fedora:~$ ls /etc/yum.repos.d/
fedora.repo
fedora-updates.repo
fedora-cisco-openh264.repo
```

And if you open one of those files, you will see the actual URL `dnf` uses to connect:

```ini
[fedora]
name=Fedora $releasever - $basearch
metalink=[https://mirrors.fedoraproject.org/metalink?repo=fedora-$releasever&arch=$basearch](https://mirrors.fedoraproject.org/metalink?repo=fedora-$releasever&arch=$basearch)
enabled=1
gpgcheck=1
```

### How Third-Party Software Plugs Into This System
You rarely have to edit `.repo` files by hand. When you install developer tools or external applications—such as **.NET**, **Docker**, or **VS Code**—their setup steps automatically drop a new `.repo` file (like `microsoft-prod.repo` or `docker-ce.repo`) straight into `/etc/yum.repos.d/`. From that point on, `dnf` automatically knows where to reach them for both installs and future updates.

To see a clean summary of every enabled repository `dnf` is currently reading—without opening any files—run:

```bash
abdullah@fedora:~$ dnf repolist
```

---

## 4. How `dnf` and `rpm` Fit Together

Now that you've seen both layers, their roles are clear:
- **`dnf` (High-Level):** Reads `/etc/yum.repos.d/` to find repo URLs, searches metadata online, resolves dependencies, downloads the needed `.rpm` files, and verifies signatures.
- **`rpm` (Low-Level):** Does the actual file unpacking and installation on disk—and stays useful when you need to inspect a standalone `.rpm` file (`rpm -qip`), list every file owned by an installed package (`rpm -ql`), or trace a file back to its package (`rpm -qf`).

---

## Key Takeaways

- **`sudo dnf install <package>`:** Finds the package, resolves missing dependencies, verifies signatures, and installs everything via `rpm`—all from a single package name.
- **Repositories (Repos):** Trusted web servers hosting `.rpm` packages and dependency metadata; `dnf` searches repos instead of random websites.
- **`/etc/yum.repos.d/`:** Where Fedora stores the `.repo` text files that tell `dnf` the URLs to reach those repos on the web (including third-party repos added by tools like .NET or Docker).
- **`dnf repolist`:** Lists all currently enabled repositories on your system.