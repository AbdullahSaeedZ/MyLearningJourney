# Process States, Signals, and Termination (`kill`, `killall`)

In the previous lesson, you saw how your **shell** tracks **job states** (`Running`, `Stopped`, `Done`). Under the hood, however, the **Linux kernel** tracks every process on the system using a slightly more detailed set of **process states**—which you already glimpsed in the **`S`** column of `ps -elf`.

Understanding these states first makes it much clearer why termination commands and signals behave the way they do.

---

## 1. Kernel Process States (The `S` Column in `ps -elf`)

At any given moment, the kernel puts every process into one of five primary states:

```text
┌──────────┬───────────────────────────┬────────────────────────────────────────────────┐
│ Code     │ State Name                │ What It Means                                  │
├──────────┼───────────────────────────┼────────────────────────────────────────────────┤
│ R        │ Running / Runnable        │ Actively executing on a CPU core, or waiting   │
│          │                           │ in line for the CPU to give it a turn.         │
├──────────┼───────────────────────────┼────────────────────────────────────────────────┤
│ S        │ Interruptible Sleep       │ Waiting for an event (like keyboard input,     │
│          │                           │ network data, or a sleep timer). Wakes up      │
│          │                           │ immediately when the event or a signal arrives.│
├──────────┼───────────────────────────┼────────────────────────────────────────────────┤
│ D        │ Uninterruptible Sleep     │ Waiting directly on hardware/disk I/O. It      │
│          │                           │ cannot respond to signals (even kill -9) until │
│          │                           │ the hardware operation finishes.               │
├──────────┼───────────────────────────┼────────────────────────────────────────────────┤
│ T        │ Stopped (Suspended)       │ Frozen in RAM (e.g., via Ctrl+Z). Consumes no  │
│          │                           │ CPU and stays paused until resumed (bg / fg).  │
├──────────┼───────────────────────────┼────────────────────────────────────────────────┤
│ Z        │ Zombie (Defunct)          │ Finished executing, but its parent hasn't read │
│          │                           │ its exit status yet. Uses no CPU/RAM—only a    │
│          │                           │ tiny lingering row in the process table.       │
└──────────┴───────────────────────────┴────────────────────────────────────────────────┘
```

> **Job States vs. Process States:**  
> **Job states** (`Running`, `Stopped`, `Done`) and **process states** (`R`, `S`, `D`, `T`, `Z`) are two different views of the same execution. Job states are the shell's simplified summary for commands launched in the current terminal, whereas process states are the kernel's exact, real-time view underneath—for example, a job labeled `Running` by the shell typically spends most of its time in `S` waiting for input or a timer, switching briefly to `R` while using the CPU.

> **Zombie vs. Orphan (Quick Distinction):**
> - **Zombie (`Z`):** A child process that has **already exited**, waiting for its parent to acknowledge it and clear its entry.
> - **Orphan:** A child process that is **still running**, even though its parent died. Linux automatically reassigns orphans to `systemd` (`PID 1`), which adopts and cleans them up later.

---

## 2. How Linux Communicates with Processes: Signals

To stop, pause, reload, or terminate a process, Linux does not physically yank power from it—it sends a **signal**. A signal is a lightweight control message sent from the kernel, another process, or your terminal to a target process.

You can reference every signal by either its **name** (e.g., `SIGTERM`) or its **numeric code** (e.g., `15`).

### The 4 Core Signals You Will Use Most

```text
┌──────────┬────────┬───────────────────────────────────────────────────────────────────┐
│ Name     │ Number │ Purpose & Shortcut                                                │
├──────────┼────────┼───────────────────────────────────────────────────────────────────┤
│ SIGHUP   │ -1     │ Hangup. Originally sent when a terminal disconnected. Today, many │
│          │        │ background services use it to reload config files without stopping.│
├──────────┼────────┼───────────────────────────────────────────────────────────────────┤
│ SIGINT   │ -2     │ Interrupt. The exact signal sent when you press Ctrl+C in the     │
│          │        │ foreground to stop a running command.                             │
├──────────┼────────┼───────────────────────────────────────────────────────────────────┤
│ SIGTERM  │ -15    │ Terminate (default for `kill`). Politely asks the process to save │
│          │        │ work, close open files, and shut down gracefully.                 │
├──────────┼────────┼───────────────────────────────────────────────────────────────────┤
│ SIGKILL  │ -9     │ Kill (brute force). The kernel terminates the process immediately │
│          │        │ with zero cleanup. Cannot be caught, blocked, or ignored.         │
└──────────┴────────┴───────────────────────────────────────────────────────────────────┘
```

---

## 3. Terminating by PID: `kill`

The **`kill`** command sends a signal to a specific process using its **PID** (Process ID):

```bash
# Default behavior: sends SIGTERM (-15) politely
abdullah@fedora:~$ kill 4821
abdullah@fedora:~$ kill -15 4821
abdullah@fedora:~$ kill -SIGTERM 4821

# Forced termination: sends SIGKILL (-9) immediately
abdullah@fedora:~$ kill -9 4821
abdullah@fedora:~$ kill -SIGKILL 4821
```

### Why `kill -15` Sometimes Appears to "Do Nothing"
Because `SIGTERM` (`-15`) is a **polite request**, a process is allowed to catch it and decide what to do:
1. It might still be cleaning up or saving data to disk.
2. It might be programmed to ignore `SIGTERM` (interactive editors and some daemons do this).
3. It might be **Stopped (`T`)** via `Ctrl+Z`—a paused process cannot react to `SIGTERM` until it is resumed with `bg` or `fg`.

**Practical Rule of Thumb:**
- Generally try **`kill <PID>`** (`-15`) **first** so the program can shut down cleanly without corrupting files.
- Fall back to **`kill -9 <PID>`** if the process is frozen, unresponsive, or refuses to exit after a few seconds.

---

## 4. Terminating by Name: `killall`

When you have multiple copies of the same program running (for example, several `sleep` commands or two `vi` sessions), looking up and killing every PID one by one is tedious.

**`killall`** sends a signal to **every process matching a given name**:

```bash
# Politely terminate every running process named 'sleep'
abdullah@fedora:~$ killall sleep

# Force-kill every running instance of 'vi'
abdullah@fedora:~$ killall -9 vi
```

> **Careful:** `killall` takes the **process name**, **not** the PID—and it hits *all* matching instances owned by your user immediately, so double-check the name before running it with `-9`.

---

## 5. Summary Reference

```text
┌──────────────────────────────┬────────────────────────────────────────────────────────┐
│ Command / Signal             │ Action                                                 │
├──────────────────────────────┼────────────────────────────────────────────────────────┤
│ kill <PID> / kill -15 <PID>  │ Sends SIGTERM (polite, graceful shutdown — default).   │
│ kill -9 <PID>                │ Sends SIGKILL (immediate, forced termination).         │
│ kill -1 <PID>                │ Sends SIGHUP (hangup / often reloads daemon config).   │
│ kill -2 <PID>                │ Sends SIGINT (same interrupt signal as Ctrl+C).        │
│ killall <name>               │ Sends SIGTERM to all processes with that exact name.   │
│ killall -9 <name>            │ Force-kills all processes with that exact name.        │
└──────────────────────────────┴────────────────────────────────────────────────────────┘
```

---

## Key Takeaways

- **Kernel Process States:** `ps -elf` reports `R` (Running), `S` (Interruptible Sleep), `D` (Uninterruptible I/O Sleep), `T` (Stopped), and `Z` (Zombie).
- **Graceful First, Brute Force Second:** `kill` defaults to **`SIGTERM` (`-15`)** to let apps clean up properly. Use **`SIGKILL` (`-9`)** only when a process ignores `-15` or is completely frozen.
- **Zombies Don't Need `-9`:** A zombie (`Z`) is already dead—it is only waiting for its parent to clear its exit entry.
- **By PID vs. By Name:** Use **`kill`** for a single `PID` and **`killall`** to terminate all running copies of a program by its name.