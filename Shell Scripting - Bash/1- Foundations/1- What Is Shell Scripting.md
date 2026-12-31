# What Is Shell Scripting?

Up to this point, whenever you wanted Linux to do something—check disk space, update packages, copy files over SSH, or restart a service—you opened a terminal, typed one command, waited for the output, and typed the next one.

**Shell scripting** simply takes those exact sequential terminal commands and places them inside a **text file** (commonly ending in `.sh`). Instead of interacting with the shell line by line, you hand the file to the shell (in our case, **Bash**) and let it execute every instruction in order.

---

## 1. Shell Scripting Is Programming

At its core, shell scripting is a form of programming—just focused on **automating system operations and workflows** rather than building full desktop or web applications. Alongside regular Linux commands, shell scripts can use standard programming building blocks such as:

* **Variables** to store data and paths.
* **Conditionals** (`if` / `else`) to make decisions based on results or exit codes.
* **Loops** (`for` / `while`) to repeat work across many files or servers.
* **Functions** to organize reusable steps.

If you have already learned programming basics (like C++ or C#), you will recognize these ideas immediately—the main difference is that the "building blocks" you orchestrate are Linux commands and system tools.

---

## 2. Why We Use Shell Scripts

### 1. Non-Interactive Execution
You cannot always sit in front of a terminal typing commands and reading output—especially when dealing with remote servers, automated builds, or **Continuous Integration (CI)** pipelines. A script lets you prepare all instructions in advance so the machine can execute them on its own.

### 2. Saving Time on Repetitive Tasks
Whenever `abdullah` finds himself running the same 5 or 10 commands over and over (setting up a project folder, backing up notes, deploying updates), saving them into a single script turns a repetitive manual routine into one quick execution.

### 3. Portability Across Linux Systems
Because a shell script runs directly on standard Linux shells and core utilities, the same script can generally handle development, operations, or data engineering tasks across **different Linux machines and distributions** (Fedora, Ubuntu, Debian, cloud servers, and containers) with minimal changes.

### 4. Task Scheduling & Automation
Scripts fit naturally under **automation**. Instead of remembering to run a maintenance or backup job every day, you can write the steps once in a script and schedule the system to execute it automatically at set times (using tools like `cron` or `systemd` timers).

---

## 3. Manual Terminal vs. Shell Script

| Approach | How It Works | Best For |
| :--- | :--- | :--- |
| **Interactive Terminal** | You type one command, read output, type the next | Quick checks, exploration, debugging |
| **Shell Script (`.sh`)** | Commands are saved in a file and run in sequence | Repeatable tasks, CI pipelines, remote automation, scheduled jobs |

---

In the next lesson, we will look at creating a first script file (`script.sh`), adding the **shebang (`#!/bin/bash`)**, and actually running it.