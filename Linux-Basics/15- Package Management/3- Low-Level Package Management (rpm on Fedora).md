# Low-Level Package Management (`rpm` on Fedora)

Before letting a high-level package manager automate everything for you, it helps to see how Linux handles individual package files directly at the low level. On Fedora, that low-level tool is **`rpm`** (RPM Package Manager).

> **Ask yourself:** When you're logged into a remote Linux server over SSH with no web browser, how do you download an `.rpm` file and inspect what it contains *before* installing it onto your system?

---

## 1. Where to Find Fedora Packages Online

If you want to browse Fedora packages manually in a web browser, there are two main official sites:
- **`packages.fedoraproject.org`** — Fedora's official package browser, where you can search for packages, check descriptions, see which Fedora releases include them, and view dependencies.
- **`koji.fedoraproject.org`** — Fedora's build system, where you can grab the direct **`.rpm` download URL** for a specific version and CPU architecture (`x86_64`, `aarch64`, `noarch`) to pass into `wget`.

---

## 2. Downloading Packages in the Terminal: `wget`

**`wget`** is **not** a package manager—it is simply a command-line file downloader. When you're working in a GUI-less environment (like a headless server or an SSH session), you can pass a direct URL (from `koji.fedoraproject.org` or another trusted source) to `wget` to pull an `.rpm` file straight to your current directory:

```bash
abdullah@fedora:~$ wget https://example.com/path/to/some-package-1.0.0-1.fc44.x86_64.rpm
```

Once the `.rpm` file is sitting on your disk, **`rpm`** takes over.

---

## 3. Core `rpm` Commands

Every major action—listing, inspecting, installing, reverse-searching, and removing—is handled by combining short flags with `rpm`:

```text
┌────────────────────────────────────┬──────────────────────────────────────────────────┐
│ Command                            │ What It Does                                     │
├────────────────────────────────────┼──────────────────────────────────────────────────┤
│ rpm -qa                            │ Lists all installed packages on the system       │
│                                    │ (often piped to grep, e.g., rpm -qa | grep git). │
├────────────────────────────────────┼──────────────────────────────────────────────────┤
│ rpm -qi <package>                  │ Shows metadata/info for an installed package     │
│                                    │ (version, size, license, summary, description).  │
├────────────────────────────────────┼──────────────────────────────────────────────────┤
│ rpm -qip <file.rpm>                │ Inspects metadata inside a downloaded .rpm file  │
│                                    │ *before* you install it.                         │
├────────────────────────────────────┼──────────────────────────────────────────────────┤
│ sudo rpm -ivh <file.rpm>           │ Installs a local .rpm file (-i = install,        │
│                                    │ -v = verbose, -h = show progress hash marks).    │
├────────────────────────────────────┼──────────────────────────────────────────────────┤
│ rpm -ql <package>                  │ Lists every file (and its FHS path) installed    │
│                                    │ by a given package.                              │
├────────────────────────────────────┼──────────────────────────────────────────────────┤
│ rpm -qf </path/to/file>            │ Reverse lookup: tells you which installed        │
│                                    │ package owns a specific file on your system.     │
├────────────────────────────────────┼──────────────────────────────────────────────────┤
│ sudo rpm -e <package>              │ Removes (erases) an installed package.           │
└────────────────────────────────────┴──────────────────────────────────────────────────┘
```

> **Tip (`-qi` vs. `-qip`):**
> - Use **`rpm -qi <name>`** for a package that is **already installed** on your machine.
> - Add **`p`** (**`rpm -qip <file.rpm>`**) when inspecting a local `.rpm` **package file** sitting on disk.

---

## 4. Practical Walkthrough

Here is what the full manual lifecycle looks like on Fedora:

```bash
# 1. Check if a package is already installed
abdullah@fedora:~$ rpm -qa | grep tree

# 2. Inspect a local .rpm file before installing it
abdullah@fedora:~$ rpm -qip tree-2.1.1-5.fc44.x86_64.rpm

# 3. Install the local .rpm file
abdullah@fedora:~$ sudo rpm -ivh tree-2.1.1-5.fc44.x86_64.rpm

# 4. Inspect detailed info of the now-installed package
abdullah@fedora:~$ rpm -qi tree

# 5. See every file the package placed across the FHS
abdullah@fedora:~$ rpm -ql tree

# 6. Reverse lookup: find which package installed /usr/bin/tree
abdullah@fedora:~$ rpm -qf /usr/bin/tree

# 7. Uninstall the package
abdullah@fedora:~$ sudo rpm -e tree
```

---

## 5. The Limitation of `rpm` (Why We Need `dnf`)

Managing software manually with `wget` + `rpm` works for tiny standalone tools, but it breaks down quickly in real-world use:
- **`rpm` does not connect to online repositories.** You have to hunt down `.rpm` files yourself.
- **`rpm` does not resolve or download missing dependencies.** If a package depends on five libraries that aren't installed yet, `rpm -ivh` fails and tells you to go find them manually.

That friction is the exact reason high-level package managers exist. In the next lesson, we'll move to **`dnf`**, which automates repository lookups, dependency resolution, installs, and system updates on Fedora.

---

## Key Takeaways

- **Finding `.rpm` Files:** Use **`packages.fedoraproject.org`** to browse package details and **`koji.fedoraproject.org`** to grab direct `.rpm` download URLs.
- **`wget`** is a terminal file downloader—useful for grabbing `.rpm` files over SSH or without a browser, not a package manager.
- **`rpm -qa` / `-qi` / `-qip`** let you list and inspect installed packages or local `.rpm` files before installing them.
- **`rpm -ql`** maps a package to all of its installed files; **`rpm -qf`** does the reverse (maps a file path back to its owning package).
- **`rpm -ivh`** installs a local `.rpm` and **`rpm -e`** removes it—but neither fetches missing dependencies from the internet.