# Executing Scripts and PATH

Once you have a script file (`first-script.sh`), there are two ways to run it from the terminal.

---

## 1. Method 1: Pass the Script to a Shell Interpreter

You can explicitly tell a shell program to read and run your file:

```bash
bash first-script.sh
```

Or with `sh`:

```bash
sh first-script.sh
```

With this method, the shell reads the file as input and executes each line in order—so it works even if the file does **not** have execute permission (`chmod +x`).

---

## 2. Method 2: Direct Execution (`./`)

Once the file is marked executable (`chmod +x first-script.sh`), you can run it directly by providing its path relative to your current directory:

```bash
./first-script.sh
```

Here, `./` means **"the current directory."**

---

## 3. Why Just Typing `first-script.sh` Fails

If you try to run the script without `./`:

```bash
first-script.sh
```

The shell responds with:

```text
bash: first-script.sh: command not found...
```

When you type a bare word in the terminal, the shell does **not** treat it as a filename in your current folder—it treats it as a **command** and searches for an executable file with that name inside the directories listed in the **`PATH`** environment variable.

You can inspect your `PATH` with:

```bash
echo $PATH
```

```text
/home/abdullah/.local/bin:/usr/local/bin:/usr/bin:/bin
```

Because your current directory is **not** listed in `PATH`, the shell cannot find `first-script.sh` as a command.

---

## 4. Workaround vs. Best Practice

### The Workaround (Not Recommended)
You *could* add your home directory (or current directory) to `PATH` so `first-script.sh` runs as a bare command. However, this is **not recommended** and is avoided in industry environments for **security reasons**: putting user-writable folders like `~` into `PATH` opens the door for accidental execution or malicious files hijacking legitimate command names.

### The Standard Approaches

| Approach | When to Use It |
| :--- | :--- |
| **`./first-script.sh`** | Running local, project-specific, or one-off scripts in your current folder. |
| **Move to `/usr/local/bin`** | Installing reusable custom scripts meant to be available system-wide for all users. |
| **Move to `~/.local/bin`** | Installing personal reusable scripts for `abdullah` only (already included in Fedora's default `PATH`). |