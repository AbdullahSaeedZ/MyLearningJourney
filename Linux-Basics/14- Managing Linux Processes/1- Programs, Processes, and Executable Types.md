# Programs, Processes, and Executable Types

Every action on a Linux machine—whether opening a code editor, running `ls`, or serving a web API—happens through processes. Understanding what a process is, where it comes from, and how it runs gives you clear visibility into what your system is doing under the hood.

---

## 1. Program vs. Process

> **Ask yourself:** Before you double-click an application or type a command in the terminal, where does that software live, and how does the computer actually turn a static file on your hard drive into something alive on your screen?

Although people often use the words interchangeably, a **program** and a **process** are two completely different states of software:

```text
 ┌─────────────────────────┐       Executed        ┌─────────────────────────┐
 │        PROGRAM          │ ────────────────────> │        PROCESS          │
 │  (Passive on Storage)   │      (Loaded into)    │    (Active in Memory)   │
 ├─────────────────────────┤                       ├─────────────────────────┤
 │ • Saved on SSD/Disk     │                       │ • Loaded into RAM       │
 │ • Compiled 0s and 1s    │                       │ • Consumes CPU cycles   │
 │ • Takes 0 RAM           │                       │ • Assigned a unique PID │
 └─────────────────────────┘                       └─────────────────────────┘
```

- **Program:** Source code that has been compiled into raw machine language—a sequence of **zeros and ones** (`0`s and `1`s) that the CPU understands—and saved as a passive file on your disk (e.g., `/usr/bin/bash` or `/usr/bin/ls`). Until you run it, it sits quietly on storage doing nothing.
- **Process:** A live, active instance of that program loaded into **RAM** and actively executed by the CPU.
- **One-to-Many Relationship:** One program on disk can spawn multiple independent processes in memory. For example, if you open three terminal windows, you have **one** terminal binary file saved on disk, but **three** separate terminal processes running in RAM.

---

## 2. Types of Executables in Linux

When you run a command or launch software, the process generally comes from one of three sources:

### 1. Compiled Binaries (e.g., C / C++ / Rust / Go)
Source code compiled directly into machine code (`0`s and `1`s) that the CPU executes natively.
- Examples: `/usr/bin/ls`, `/usr/bin/grep`, or a compiled C application (`./my_app`).
- These are standalone binary files (typically in ELF format on Linux).

### 2. External Scripts (e.g., Shell Scripts, Python)
Plain-text files containing a sequence of commands or instructions interpreted line by line at runtime rather than pre-compiled into machine code.
- They can live anywhere on the filesystem (e.g., `~/scripts/deploy.sh`).
- As long as the file has execute permission (`+x`), Linux reads the shebang line at the top (such as `#!/bin/bash`) and launches the interpreter to run it.

### 3. Shell Built-In Commands
Commands compiled directly into the shell program itself (like Bash or Zsh) rather than existing as separate files on disk.
- Examples: `cd`, `echo`, `pwd`, `export`, `exit`.
- When you run `cd`, the shell does not launch a new external process—it executes the instruction directly inside its own existing process.

> **Quick Check (`type` command):** You can verify whether any command is an external binary, a script, or a shell built-in using `type`:
> ```bash
> abdullah@fedora:~$ type cd ls
> cd is a shell builtin
> ls is aliased to `ls --color=auto'
> ```

---

## 3. How and Where Processes Run

Processes do not always require a user sitting in front of a terminal window. Depending on their purpose, they run in different modes:

```text
┌──────────────────────────────┬────────────────────────────────────────────────────────┐
│ Execution Mode               │ How It Operates                                        │
├──────────────────────────────┼────────────────────────────────────────────────────────┤
│ Foreground (Interactive)     │ Attached to your active terminal or GUI window;        │
│                              │ you see its output and interact with it directly.      │
├──────────────────────────────┼────────────────────────────────────────────────────────┤
│ Background (Daemons)         │ Runs silently behind the scenes without a terminal UI  │
│                              │ (e.g., SSH server, networking, audio services).        │
├──────────────────────────────┼────────────────────────────────────────────────────────┤
│ Scheduled                    │ Triggered automatically at specific times or intervals │
│                              │ (e.g., automated backups via cron or systemd timers).  │
├──────────────────────────────┼────────────────────────────────────────────────────────┤
│ Remote                       │ Launched over the network (e.g., via an SSH session).  │
└──────────────────────────────┴────────────────────────────────────────────────────────┘
```

> **Terminology Note:** Background system services in Linux are traditionally called **daemons** and often end with the letter **`d`** (such as `sshd`, `systemd`, or `dockerd`).

---

## 4. Summary Reference

```text
┌──────────────────────────────┬────────────────────────────────────────────────────────┐
│ Concept                      │ Core Definition                                        │
├──────────────────────────────┼────────────────────────────────────────────────────────┤
│ Program                      │ Compiled machine code (0s and 1s) saved on disk.       │
│ Process                      │ Running instance of a program loaded into RAM.         │
│ Compiled Binary              │ Native machine-code executable (e.g., C program, ls).  │
│ External Script              │ Interpreted text file stored on disk (e.g., script.sh).│
│ Shell Built-In               │ Command built directly into the shell (e.g., cd, pwd). │
│ Daemon                       │ Background process running without user interaction.   │
└──────────────────────────────┴────────────────────────────────────────────────────────┘
```

---

## Key Takeaways

- **Disk vs. Memory:** A program is static machine code (zeros and ones) saved on disk; a process is that program loaded into RAM and actively running.
- **Multiple Instances:** Launching the same program multiple times creates separate processes, each with its own memory space and ID.
- **Three Execution Sources:** Commands you run are either compiled binaries on disk, external script files, or built-in shell commands.
- **Visibility:** Processes can run interactively in front of you, silently in the background as daemons, on a schedule, or remotely over SSH.