# Inspecting Processes: Snapshots vs. Live Monitoring

To diagnose slow applications, verify that background daemons are running, or track down runaway tasks, you need to inspect active processes. Linux divides process inspection into two distinct approaches: **static snapshots** (capturing the exact state of the system at the moment you press Enter) and **live monitoring** (continuously refreshing interactive dashboards).

---

## 1. Point-in-Time Snapshots: `ps`

The **`ps`** (process status) command queries the kernel and prints a **static snapshot** of running processes at the exact millisecond you execute the command. If a process starts or exits one second later, your terminal output will not update automatically.

By default, running `ps` alone shows only processes attached to your current terminal session:

```bash
abdullah@fedora:~$ ps
    PID TTY          TIME CMD
   2040 pts/0    00:00:00 bash
   2418 pts/0    00:00:00 ps
```

### Expanding Scope and Detail with Flags:

```text
┌──────────────────────────────┬────────────────────────────────────────────────────────┐
│ Command                      │ What It Displays                                       │
├──────────────────────────────┼────────────────────────────────────────────────────────┤
│ ps                           │ Only processes running in your current terminal.       │
│ ps -a                        │ Processes across active terminals (excludes daemons).  │
│ ps -e                        │ Every single process on the system (user + daemons).   │
│ ps -f                        │ Full-format horizontal table (adds UID, PPID, CMD args).│
│ ps -l                        │ Long-format table (adds process state, priority, memory)│
│ ps -elf                      │ Combined diagnostic standard: all processes with full  │
│                              │ columns and kernel state details.                      │
└──────────────────────────────┴────────────────────────────────────────────────────────┘
```

### Diagnostic Standard: `ps -elf`
In practical troubleshooting, combining `-e` (everyone), `-l` (long format), and `-f` (full format) gives you a complete horizontal table of the entire machine:

```bash
abdullah@fedora:~$ ps -elf | head -n 5
F S UID          PID    PPID  C PRI  NI ADDR SZ WCHAN  STIME TTY          TIME CMD
4 S root           1       0  0  80   0 - 43120 ep_pol 08:00 ?        00:00:02 /usr/lib/systemd/systemd
1 S root           2       0  0  60 -20 -     0 kthrea 08:00 ?        00:00:00 [kthreadd]
```

#### Key Columns to Recognize:
- **`S` (State):** Current status of the process (e.g., `R` = Running, `S` = Sleeping/waiting, `Z` = Zombie).
- **`UID`:** The user account that owns the process.
- **`PID` & `PPID`:** The process ID and its parent process ID.
- **`CMD`:** The exact command and arguments used to launch the process.

> **Tip:** Because `ps -elf` prints hundreds of lines, pipe it into `grep` to locate a specific program (e.g., `ps -elf | grep sshd`) or into `less` to scroll through the table.

---

## 2. Visualizing Parent-Child Branches: `pstree`

While `ps -elf` displays `PID` and `PPID` numbers in flat rows, reading numeric IDs makes it hard to visualize who spawned whom. **`pstree`** renders running processes as an indented visual tree branching out from `systemd` (`PID 1`):

```bash
abdullah@fedora:~$ pstree
systemd─┬─NetworkManager───2*[{NetworkManager}]
        ├─sshd
        ├─systemd─┬─(sd-pam)
        │         ├─kitty───bash───pstree
        │         └─niri───waybar
```

- Notice how easy it is to trace your exact terminal chain: `systemd` $\rightarrow$ `kitty` $\rightarrow$ `bash` $\rightarrow$ `pstree`.
- Use **`pstree -p`** if you want each branch label to include its numeric `PID` in parentheses.

---

## 3. Live Process Monitoring: `top`, `htop`, and `btop`

When you need to watch CPU usage, RAM consumption, or active processes fluctuate in real time, static snapshots are no longer enough. Interactive monitors refresh the terminal screen continuously every few seconds.

### A. `top` (Universal Pre-Installed Baseline)
**`top`** is included out of the box on virtually every Linux distribution and minimal server image.
- Displays system uptime, load averages, total CPU/RAM usage, and a live-updating list of top resource-consuming processes.
- **Limitation:** Its interface is monochrome, text-heavy, and relies on single-letter keyboard shortcuts rather than intuitive menus.
- Press **`q`** to exit.

---

### B. `htop` (Interactive Terminal Standard)
**`htop`** is a widely used, color-coded upgrade over `top` (usually installed via your package manager):
- **Visual Resource Bars:** Displays individual usage meters for every CPU core, memory (RAM), and swap space at the top of the screen.
- **Mouse & Arrow Navigation:** Scroll vertically and horizontally through full command paths without text truncation.
- **Built-In Actions (Function Keys):**
    - **`F3`:** Search for a process by name.
    - **`F4`:** Filter the list to show only matching processes.
    - **`F5`:** Toggle tree view (similar to `pstree`, live).
    - **`F6`:** Sort by CPU%, Memory%, PID, or User.
    - **`F9`:** Terminate/kill a selected process cleanly without typing separate commands.
    - **`F10` (or `q`):** Quit.

---

### C. `btop` (Modern Visual Resource Monitor)
**`btop`** is a modern terminal resource monitor with high-resolution braille graphs and full system telemetry:
- Combines live process inspection with real-time graphs for **CPU cores, RAM, disk I/O throughput, and network bandwidth** on a single screen.
- Supports full mouse interaction, Vim-style navigation (`j`/`k`), instant filtering (`f`), and process termination (`k` or `Del`).

```text
┌──────────────────────┬────────────────────────┬──────────────────────────────────────────┐
│ Tool                 │ Availability           │ Best Use Case                            │
├──────────────────────┼────────────────────────┼──────────────────────────────────────────┤
│ top                  │ Pre-installed everywhere│ Quick checks on remote servers/containers│
│ htop                 │ Installable package    │ Fast interactive sorting, tree, and kill │
│ btop                 │ Installable package    │ Complete visual system + process telemetry│
└──────────────────────┴────────────────────────┴──────────────────────────────────────────┘
```

---

## 4. Summary Reference

```text
┌──────────────────────────────┬────────────────────────────────────────────────────────┐
│ Command                      │ Inspection Mode & Purpose                              │
├──────────────────────────────┼────────────────────────────────────────────────────────┤
│ ps                           │ Static snapshot of processes in the current terminal.  │
│ ps -a                        │ Static snapshot across active terminals.               │
│ ps -e                        │ Static snapshot of every process on the system.        │
│ ps -elf                      │ Full diagnostic snapshot table with PIDs, state, & args│
│ pstree                       │ Visualizes parent-child process branches as a tree.    │
│ top                          │ Basic live-updating process monitor (pre-installed).   │
│ htop                         │ Interactive live monitor with per-core bars & F-keys.  │
│ btop                         │ Modern visual dashboard (CPU, RAM, disk, net, processes)│
└──────────────────────────────┴────────────────────────────────────────────────────────┘
```

---

## Key Takeaways

- **Snapshots vs. Live:** `ps` and `pstree` capture a frozen moment from when you pressed Enter; `top`, `htop`, and `btop` update continuously in real time.
- **Diagnostic Combination:** Use `ps -elf` when you need a complete table of all processes, owners, parent IDs, and states—especially when piping to `grep`.
- **Tree Clarity:** Use `pstree` to visually trace how processes branch down from `systemd`.
- **Right Live Monitor:** Rely on `top` when working on minimal servers where nothing extra is installed, and use `htop` or `btop` on your workstation for fast visual diagnostics.