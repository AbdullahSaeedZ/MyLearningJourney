# Creating and Extracting Archives with tar

Now ask yourself: if you have a project folder filled with source files, subdirectories, and executable scripts, how do you pack the entire directory tree into a single `.tar` bundle without losing permissions, inspect what is inside that bundle before unpacking it, and extract it cleanly onto another machine?

In Linux, the standard utility for this job is **`tar`** (short for **Tape Archive**).

---

## 1. What `tar` Does Under the Hood

Originally written in the 1970s to stream sequential backups onto magnetic tape drives, `tar` walks through a directory tree and concatenates every file into one continuous stream of bytes—prepending a small 512-byte metadata header (filename, permissions, owner, timestamp) before each file's raw contents.

```text
 project/
 ├── main.cs (4 KB)
 └── config/
     └── settings.json (2 KB)

        │
        ▼  tar -cvf project.tar project/

 ┌──────────────────────────────────────────────────────────────────┐
 │ [Header] main.cs (4 KB) | [Header] config/settings.json (2 KB)   │  ──> project.tar (~7 KB)
 └──────────────────────────────────────────────────────────────────┘
```

Notice two critical details:
1. **No Compression:** `tar` alone does not shrink file sizes. The resulting `.tar` file is slightly *larger* than the original files combined due to the metadata headers.
2. **Non-Destructive:** Creating a `.tar` archive leaves your original files and directories completely untouched.

---

## 2. Core `tar` Operation Flags

`tar` requires you to specify **one primary action** alongside modifier flags:

```text
┌────────┬───────────────┬──────────────────────────────────────────────────────────┐
│ Flag   │ Meaning       │ Purpose                                                  │
├────────┼───────────────┼──────────────────────────────────────────────────────────┤
│ -c     │ Create        │ Builds a new .tar archive from files or directories.     │
│ -t     │ List (Table)  │ Displays the contents of an archive without extracting.  │
│ -x     │ Extract       │ Unpacks files and directories out of a .tar archive.     │
├────────┼───────────────┼──────────────────────────────────────────────────────────┤
│ -v     │ Verbose       │ Prints each file path as tar processes it.               │
│ -f     │ File          │ Specifies the archive filename (MUST come right before   │
│        │               │ the archive name).                                       │
└────────┴───────────────┴──────────────────────────────────────────────────────────┘
```

> **Critical Rule for `-f`:** Because `-f` expects the archive's filename immediately after it, always place `f` at the **end** of your combined flag cluster (e.g., `-cvf`, `-xvf`, `-tvf`). Writing `-cfv archive.tar` tells `tar` to create an archive literally named `v`.

---

## 3. Creating an Archive (`tar -cvf`)

Suppose you have a directory named `backend_app/` containing your code and scripts:

```bash
abdullah@fedora:~$ tar -cvf backend_app.tar backend_app/
backend_app/
backend_app/Program.cs
backend_app/deploy.sh
backend_app/config/
backend_app/config/appsettings.json
```

### Breakdown:
* **`-c`**: Create a new archive.
* **`-v`**: Print every file/folder being packed into the bundle.
* **`-f backend_app.tar`**: Write the output to `backend_app.tar`.
* **`backend_app/`**: The source directory to archive.

Verify that both the original folder and the new `.tar` bundle exist side by side:

```bash
abdullah@fedora:~$ ls -lh
drwxr-xr-x. 3 abdullah abdullah 4.0K Dec  7 09:40 backend_app
-rw-r--r--. 1 abdullah abdullah  10K Dec  7 09:41 backend_app.tar
```

---

## 4. Inspecting an Archive Without Unpacking (`tar -tvf`)

When you download a `.tar` archive from the internet, extracting it blindly can dump hundreds of loose files directly into your current directory. Always inspect the archive's structure first using **`-t`**:

```bash
abdullah@fedora:~$ tar -tvf backend_app.tar
drwxr-xr-x abdullah/abdullah 0 2026-12-07 09:40 backend_app/
-rw-r--r-- abdullah/abdullah 1240 2026-12-07 09:40 backend_app/Program.cs
-rwxr-xr-x abdullah/abdullah 310 2026-12-07 09:40 backend_app/deploy.sh
drwxr-xr-x abdullah/abdullah 0 2026-12-07 09:40 backend_app/config/
-rw-r--r-- abdullah/abdullah 512 2026-12-07 09:40 backend_app/config/appsettings.json
```

Notice that `tar -tvf` confirms two vital things before you unpack anything:
1. Everything is safely wrapped inside a top-level `backend_app/` directory (so it won't clutter your working directory).
2. Executable permissions (`-rwxr-xr-x` on `deploy.sh`) are preserved inside the archive.

---

## 5. Extracting an Archive (`tar -xvf`)

To unpack the archive back into live files and directories, replace `-c` (create) with **`-x`** (extract):

```bash
abdullah@fedora:~$ tar -xvf backend_app.tar
backend_app/
backend_app/Program.cs
backend_app/deploy.sh
backend_app/config/
backend_app/config/appsettings.json
```

### Extracting to a Specific Directory (`-C`)
By default, `tar -xvf` extracts into your **current working directory**. To unpack into a different target folder (which must already exist), add the uppercase **`-C`** (change directory) flag:

```bash
abdullah@fedora:~$ mkdir /tmp/extracted_app
abdullah@fedora:~$ tar -xvf backend_app.tar -C /tmp/extracted_app
```

---

## Key Takeaways

* **Purpose of `tar`:** Bundles entire directory trees, files, and Linux metadata (permissions, ownership, timestamps) into a single `.tar` file without compressing it.
* **The Three Core Actions:**
    * `tar -cvf <archive.tar> <target>`: **C**reate an archive.
    * `tar -tvf <archive.tar>`: **L**ist contents safely before extracting.
    * `tar -xvf <archive.tar>`: E**x**tract contents into the current directory (or `-C <dir>` for a specific destination).
* **Flag Ordering:** Always keep `f` last in the option cluster (`-cvf`, `-tvf`, `-xvf`) so the archive filename immediately follows it.