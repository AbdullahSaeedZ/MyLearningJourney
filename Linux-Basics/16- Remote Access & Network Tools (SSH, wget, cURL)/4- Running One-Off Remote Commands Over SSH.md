# Running One-Off Remote Commands Over SSH

In the previous lesson, we walked through the full lifecycle of an **interactive SSH session**: connecting to the Server, trusting its host key, entering a password, typing commands inside the remote shell, and closing the session with `exit`.

That workflow works well when you plan to spend several minutes administering a server. Often, though, you only need to check one piece of information—like disk usage or system uptime—and immediately get back to your local terminal. Opening a full shell just to run a single command and type `exit` is unnecessary friction.

SSH solves this by letting you run **one-off remote commands** directly from your Client terminal without ever starting an interactive shell.

---

## Our Scenario

* **Client (You):** `abdullah` sitting at a Fedora workstation.
* **Server (Remote Machine):** A headless Linux server located at `203.0.113.45` (already trusted in `~/.ssh/known_hosts`).

> **Testing locally on Fedora:** Replace `203.0.113.45` with `localhost` while `sshd` is running (`sudo systemctl start sshd`) to run the exact same workflow against your own machine.

---

## 1. Basic Syntax

To run a single command on the Server, append the command directly after the SSH destination:

```bash
ssh abdullah@203.0.113.45 "<command>"
```

What happens behind the scenes is identical to an interactive login, except SSH skips opening a persistent shell prompt:

1. Your **Client** connects to `203.0.113.45` and verifies the server's host key against `~/.ssh/known_hosts`.
2. The **Server** authenticates `abdullah` (via password or SSH key pair).
3. The **Server** executes `<command>` on `203.0.113.45`.
4. The command's output is streamed straight back to your **Client** terminal.
5. SSH **closes the connection automatically** as soon as the command finishes.

---

## 2. Practical Examples

### Check how long the Server has been running
```bash
ssh abdullah@203.0.113.45 "uptime"
```
```text
abdullah@203.0.113.45's password:
 03:56:12 up 14 days,  6:22,  0 users,  load average: 0.08, 0.05, 0.01
```

Notice that your terminal prompt never changes to `[abdullah@server ~]$`—the output prints locally, and you are immediately back on your Fedora prompt.

### Check disk space on the Server
```bash
ssh abdullah@203.0.113.45 "df -h"
```

### Confirm the Server's hostname and running kernel
```bash
ssh abdullah@203.0.113.45 "hostname && uname -r"
```

---

## 3. Why Quotes Matter (Client vs. Server Expansion)

Wrapping the remote command in **quotes** is good habit—especially when chaining commands with `&&`, pipes (`|`), or redirection (`>`). Without quotes, your **local Client shell** intercepts those operators and tries to run the second half on your own Fedora machine instead of on the Server.

Compare these two commands:

```bash
# Unquoted: the pipe runs LOCALLY on abdullah's Fedora Client
ssh abdullah@203.0.113.45 ps aux | grep nginx

# Quoted: the entire pipeline runs REMOTELY on 203.0.113.45
ssh abdullah@203.0.113.45 "ps aux | grep nginx"
```

Using **single quotes** (`'...'`) goes one step further when the command contains variables like `$USER` or `$HOME`:

```bash
# Double quotes expand $HOME on the LOCAL Client before sending
ssh abdullah@203.0.113.45 "echo $HOME"

# Single quotes pass $HOME literally so the REMOTE Server expands it
ssh abdullah@203.0.113.45 'echo $HOME'
```

---

## 4. Interactive Session vs. One-Off Command

| Feature | Interactive Session | One-Off Remote Command |
| :--- | :--- | :--- |
| **Command** | `ssh abdullah@203.0.113.45` | `ssh abdullah@203.0.113.45 "uptime"` |
| **Prompt changes to Server?** | Yes — stays inside remote shell | No — output prints in local Client terminal |
| **How it closes** | Manually with `exit` | Automatically once the command completes |
| **Best suited for** | Multi-step troubleshooting, editing configs, exploring files | Quick checks, backups, health scripts, automation across multiple servers |

---

## 5. Where This Leads

Running one-off commands becomes far more powerful when paired with **SSH key pair authentication** (covered conceptually in Lesson 2). Without having to type a password on every invocation, scripts and sysadmins can check dozens of servers in seconds with a single command loop—setting the stage for SSH configuration files and passwordless key setup next.