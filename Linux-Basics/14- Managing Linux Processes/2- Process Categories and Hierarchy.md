# Process Categories and the Boot Hierarchy

Once a Linux machine powers on, dozens—and eventually hundreds—of processes start running simultaneously. To keep everything organized, Linux classifies processes by ownership and tracks every single one in a strict parent-child tree starting from the moment the system boots.

---

## 1. System Processes vs. User Processes

Every running process in Linux generally falls into one of two broad categories based on who started it and why it exists:

```text
┌─────────────────────────┬────────────────────────────────────────────────────────────┐
│ Category                │ Origin & Purpose                                           │
├─────────────────────────┼────────────────────────────────────────────────────────────┤
│ System Processes        │ Launched automatically at startup by the kernel or init    │
│                         │ system to keep hardware, networking, and core services     │
│                         │ running (e.g., systemd, sshd, NetworkManager).             │
├─────────────────────────┼────────────────────────────────────────────────────────────┤
│ User Processes          │ Launched manually by a logged-in user via a terminal or    │
│                         │ graphical desktop environment (e.g., bash, Rider, Firefox).│
└─────────────────────────┴────────────────────────────────────────────────────────────┘
```

- **System Processes:** Usually owned by `root` or dedicated system accounts (such as `systemd-journald` or `dbus`). They start during boot and stay alive in the background until shutdown.
- **User Processes:** Owned by your user account (`abdullah`). When you close your terminal or log out of your graphical session, these processes terminate.

---

## 2. Process Lineage: PID and PPID

In Linux, a new process does not simply appear out of nowhere—an existing process creates (spawns) it. To track this family tree, the kernel assigns two identification numbers to every process:

- **PID (Process ID):** A unique positive integer assigned to the process when it starts.
- **PPID (Parent Process ID):** The PID of the parent process that created it.

```text
 ┌──────────────────────┐
 │   Terminal (bash)    │  PID: 2040  (Parent)
 │   PPID: 1980         │
 └──────────┬───────────┘
            │ spawns
            ▼
 ┌──────────────────────┐
 │   ls -la             │  PID: 2115  (Child)
 │   PPID: 2040         │
 └──────────────────────┘
```

When you type `ls` in your terminal:
1. Your shell (`bash`, PID `2040`) acts as the **parent**.
2. It spawns `ls` (PID `2115`) as a **child**, whose **PPID** is recorded as `2040`.
3. Once `ls` finishes printing the directory contents, it exits and returns control back to its parent shell.

---

## 3. The Root of the Tree: Kernel, `init`, and `systemd`

If every process has a parent, where does the chain begin? All processes running on a Linux system branch out from a single main process initialized during startup.

1. **The Kernel (`PID 0`):** When you power on the computer, the bootloader loads the **Linux Kernel** into memory. Internally, the kernel's core scheduler task is represented as **`PID 0`**. It initializes hardware drivers, mounts the filesystem, and prepares the environment to launch user space.


2. **The First Userspace Process (`PID 1`):** Once the kernel finishes setting up hardware, it launches one primary userspace process and assigns it **`PID 1`**. 


3. Every other system service, login screen, desktop session, and terminal command branches out from `PID 1`:
- **SysVinit (`init`) — Legacy Distributions:** Historically, older Linux distributions called this main process **SysVinit** (shortened to `init`). It started background services one by one sequentially using shell scripts.
   
   
- **`systemd` — Modern Distributions:** Nearly all modern Linux distributions (such as Fedora, Ubuntu, Debian, and Arch) replace `init` with **`systemd`** as `PID 1`. It starts services in parallel for faster boot times and actively monitors and restarts crashed background services.

### How the Process Hierarchy Looks:

```text
               ┌─────────────────────────────┐
               │       Linux Kernel          │
               │           PID 0             │
               └──────────────┬──────────────┘
                              │ starts first userspace process
                              ▼
               ┌─────────────────────────────┐
               │     systemd (or init)       │
               │           PID 1             │
               └──────────────┬──────────────┘
                              │ branches into all system & user processes
              ┌───────────────┴───────────────┐
              ▼                               ▼
 ┌─────────────────────────┐     ┌─────────────────────────┐
 │    System Daemons       │     │     User Sessions       │
 │ (sshd, NetworkManager)  │     │ (Niri / GNOME / bash)   │
 └─────────────────────────┘     └──────────────┬──────────┘
                                                │
                                                ▼
                                 ┌─────────────────────────┐
                                 │    Your Applications    │
                                 │ (Rider, terminal, curl) │
                                 └─────────────────────────┘
```

> **Quick Check:** You can inspect `PID 1` directly on your machine using `ps`:
> ```bash
> abdullah@fedora:~$ ps -p 1 -o pid,ppid,comm
>     PID    PPID COMMAND
>       1       0 systemd
> ```
> Notice how `systemd` has `PID 1` and its parent (`PPID`) is `0` (the kernel).

---

## 4. Summary Reference

```text
┌──────────────────────────────┬────────────────────────────────────────────────────────┐
│ Term / Identifier            │ Role in the System                                     │
├──────────────────────────────┼────────────────────────────────────────────────────────┤
│ System Process               │ Started at boot to run core OS and hardware services.  │
│ User Process                 │ Started by a user in a terminal or desktop session.    │
│ PID (Process ID)             │ Unique numeric identifier for a running process.       │
│ PPID (Parent Process ID)     │ The PID of the parent process that spawned the child.  │
│ PID 0 (Kernel)               │ The core OS kernel that bootstraps the machine.        │
│ PID 1 (systemd / init)       │ The root userspace ancestor of all other processes.    │
└──────────────────────────────┴────────────────────────────────────────────────────────┘
```

---

## Key Takeaways

- **Two Main Categories:** System processes keep the operating system alive from boot; user processes are applications and commands launched by you.
- **Parent-Child Tree:** Every process tracks its own `PID` and its creator's `PPID`, forming a continuous hierarchy.
- **From `init` to `systemd`:** Legacy distributions used `SysVinit` (`init`) as `PID 1`, while modern distributions use `systemd`.
- **The Root Ancestor:** All running processes branch downward from `systemd` (`PID 1`), which itself is started directly by the kernel (`PID 0`).