# SSH Client Configuration File (`~/.ssh/config`)

In the previous lessons, every connection required typing out the full username and address—such as `ssh abdullah@203.0.113.45`—for both interactive sessions and one-off remote commands.

Managing a single server that way is easy enough. Once you work with multiple servers, different usernames, and custom ports, memorizing IP addresses and typing long commands every time gets tedious quickly. SSH solves this on the **Client** side with a personal configuration file: **`~/.ssh/config`**.

---

## Our Scenario

* **Client (You):** `abdullah` sitting at a Fedora workstation.
* **Server (Remote Machine):** A headless Linux server located at `203.0.113.45`.

> **Client vs. Server Config:** `~/.ssh/config` only controls how *your Client* initiates outgoing connections. The server's own configuration (which controls whether port `22` is open or whether password login is allowed) lives in a completely separate file on the Server: `/etc/ssh/sshd_config`.

---

## 1. Check If `~/.ssh/config` Exists (and Create It)

Depending on the Linux distribution and setup, `~/.ssh/config` may not exist by default. If it is missing, creating it is straightforward:

```bash
ls -la ~/.ssh/config
```

If you see `No such file or directory`, create the file and set restrictive permissions:

```bash
touch ~/.ssh/config
chmod 600 ~/.ssh/config
```

* **Why `chmod 600` matters:** OpenSSH is strict about security. If `~/.ssh/config` is readable or writable by other users on the system, `ssh` will refuse to use it and print a `Bad owner or permissions` error. `600` ensures only `abdullah` can read and write it.

---

## 2. Defining a Host Alias

Open `~/.ssh/config` in a text editor and define an alias block using this structure:

```sshconfig
Host lab-server
  HostName 203.0.113.45
  Port 22
  User abdullah
```

*(For testing locally on Fedora, set `HostName localhost` or `127.0.0.1` instead of `203.0.113.45`.)*

What each directive does:
* **`Host`:** The short **alias** you invent to identify the machine (e.g., `lab-server`, `prod-web`, or `db`). This is what you type after `ssh`.
* **`HostName`:** The actual IP address or domain name of the remote Server.
* **`Port`:** The port your Client should connect to (`22` is the default). If an administrator moves the Server's SSH daemon to a custom port (for example, `2222`), setting `Port 2222` here means you never have to remember to pass `-p 2222` on the command line. *(Changing the `Port` line in your Client config only tells the Client where to knock—it does not change the port on the Server itself.)*
* **`User`:** The Linux account name on the Server to log in as.

The two-space indentation under `Host` is not strictly required by SSH, but it makes the file much easier to scan when you have several servers listed:

```sshconfig
Host lab-server
  HostName 203.0.113.45
  Port 22
  User abdullah

Host backup-box
  HostName 198.51.100.12
  Port 2222
  User abdullah
```

---

## 3. Connecting Using the Alias

After saving `~/.ssh/config`, `abdullah` no longer needs to type the username, IP address, or port:

```bash
ssh lab-server
```

SSH automatically reads `~/.ssh/config`, finds the `lab-server` block, expands it behind the scenes into `ssh -p 22 abdullah@203.0.113.45`, verifies the server's host key in `~/.ssh/known_hosts`, and prompts for the password right away:

```text
abdullah@203.0.113.45's password:
```

Aliases work identically with **one-off remote commands** from Lesson 4:

```bash
ssh lab-server "uptime"
```

---

With server shortcuts cleanly in place inside `~/.ssh/config`, the next lesson moves into setting up **SSH key pairs** so `abdullah` can authenticate securely without typing a password on every login.