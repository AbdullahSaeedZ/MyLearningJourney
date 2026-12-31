# Creating Your First Script File

## 1. File Extensions in Linux

When creating a shell script, people commonly end the filename with `.sh` (for example, `first-script.sh`). However, **Linux does not require file extensions**—it determines how to run a file based on its **contents and permissions**, not its name.

* `first-script.sh` and `first-script` behave the exact same way in Linux.
* Adding `.sh` is simply a **convention** that makes it immediately clear to humans and text editors that the file contains shell commands.

---

## 2. Creating the Script File

Using `nano`, create a new file called `first-script.sh`:

```bash
nano first-script.sh
```

Inside the file, add a sequence of regular Linux commands, one per line:

```bash
ls
date
whoami
echo "Hello, script!"
```

Save and exit `nano` (`Ctrl + O`, `Enter`, `Ctrl + X`).

---

## 3. Making the Script Executable (`chmod +x`)

At this point, `first-script.sh` is just a plain text file. Linux will not let you execute it directly because it does not have **execute permission**.

Use `chmod` (change mode) with `+x` to add execute permission:

```bash
chmod +x first-script.sh
```

Verify the change with `ls -l`:

```bash
ls -l first-script.sh
```

```text
-rwxr-xr-x. 1 abdullah abdullah 41 Dec 31 08:25 first-script.sh
```

The `x` bits confirm that the file is now executable—just like standard commands you run in the terminal (note that most built-in commands like `ls` are compiled binary executables rather than scripts, though the shell launches both the same way once they are marked executable).