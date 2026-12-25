# AppImage (Portable Single-File Apps)

In the previous lessons, you saw how **`dnf`** installs native `.rpm` packages across the FHS and how **`flatpak`** installs sandboxed apps from a central remote like Flathub. Both approaches rely on a package manager to download, track, and update software.

**AppImage** skips the package manager and the central store altogether. It is Linux's closest equivalent to a portable single-file executable on Windows: **one file equals one app.**

---

## 1. How AppImage Works (One File, No FHS Scattering)

An `.AppImage` file is a compressed disk image that packs an application's binary, icons, and all of its required libraries into a single standalone file.

When you launch it:
- Nothing is copied into `/usr/bin`, `/usr/lib`, or `/etc`.
- It temporarily mounts itself in memory, runs the app, and cleanly unmounts when you close it.
- To "uninstall" an AppImage, you simply delete that single `.AppImage` file.

Because it never touches your base system libraries, you can even keep **two different versions** of the same app side by side in the same folder without conflicts.

---

## 2. How to Run an AppImage on Fedora

Since there is no central store or `appimage install` command, you download the `.AppImage` file directly from the developer's website or GitHub Releases page, mark it as executable, and run it.

```bash
# 1. Navigate to where you downloaded the file
abdullah@fedora:~$ cd ~/Downloads

# 2. Give the file execute permission
abdullah@fedora:~$ chmod +x SomeApp-x86_64.AppImage

# 3. Run it directly
abdullah@fedora:~$ ./SomeApp-x86_64.AppImage
```

> **Tip (Organizing AppImages):** Instead of leaving `.AppImage` files scattered inside `~/Downloads`, most Linux users create a dedicated folder such as `~/Applications/` and store them there.

---

## 3. Common Trade-Offs (Pros & Cons)

Because AppImage deliberately avoids package managers and central repositories, it comes with clear strengths and limitations:

```text
┌───────────────────────────────────────┬───────────────────────────────────────────────┐
│ Pros                                  │ Cons                                          │
├───────────────────────────────────────┼───────────────────────────────────────────────┤
│ Zero installation—download, chmod +x, │ No built-in auto-updates; you typically have  │
│ and run immediately.                  │ to re-download newer versions manually.       │
├───────────────────────────────────────┼───────────────────────────────────────────────┤
│ Completely portable—works across      │ No automatic desktop menu entry or icon       │
│ almost any Linux distro or USB drive. │ integration unless you add one manually.      │
├───────────────────────────────────────┼───────────────────────────────────────────────┤
│ Clean removal—just delete the file;   │ Larger file sizes, since each AppImage        │
│ nothing is scattered across the FHS.  │ bundles its own libraries inside the file.    │
├───────────────────────────────────────┼───────────────────────────────────────────────┤
│ Easy to test multiple versions of an  │ No sandboxing by default (unlike Flatpak),    │
│ app side by side without conflicts.   │ so only download from developers you trust.   │
└───────────────────────────────────────┴───────────────────────────────────────────────┘
```

*(If you use a lot of AppImages and want automatic app-menu integration, lightweight helper tools like **Gear Lever**—available on Flathub—can manage them for you.)*

---

## 4. Which Method Should You Use?

Now that you have seen the entire Linux packaging landscape on Fedora, choosing the right tool comes down to what you are installing:

```text
┌──────────────────┬────────────────────────────────────────────────────────────────────┐
│ Tool / Format    │ Best Used For                                                      │
├──────────────────┼────────────────────────────────────────────────────────────────────┤
│ dnf (Native)     │ CLI tools, system libraries, drivers, compilers, and backend       │
│                  │ services (databases, containers, runtimes).                        │
├──────────────────┼────────────────────────────────────────────────────────────────────┤
│ rpm (Low-Level)  │ Inspecting standalone .rpm files (`-qip`), listing installed files │
│                  │ (`-ql`), or reverse-searching a file path (`-qf`).                 │
├──────────────────┼────────────────────────────────────────────────────────────────────┤
│ Flatpak /        │ Everyday desktop GUI apps (browsers, chat, media, editors) when    │
│ Flathub          │ you want sandboxing, up-to-date versions, and easy updates.        │
├──────────────────┼────────────────────────────────────────────────────────────────────┤
│ AppImage         │ Portable tools, testing a specific app version without installing  │
│                  │ it, or apps not available in `dnf` or Flathub.                     │
└──────────────────┴────────────────────────────────────────────────────────────────────┘
```

---

## Key Takeaways

- **One File = One App:** An `.AppImage` bundles the app and its libraries into a single portable file without scattering anything across the FHS.
- **No Install Step:** Download the `.AppImage`, run `chmod +x <file>`, and launch it with `./<file>`; delete the file to remove it.
- **Trade-Offs:** Great for portability and quick testing, but lacks built-in updates, automatic desktop shortcuts, and default sandboxing—so reserve it for trusted developers and apps unavailable via `dnf` or Flatpak.