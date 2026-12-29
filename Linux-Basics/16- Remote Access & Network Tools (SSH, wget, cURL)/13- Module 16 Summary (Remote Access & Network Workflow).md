# Module 16 Summary: Remote Access & Network Workflow

**SSH (Secure Shell)** is an encrypted protocol for connecting to remote (often headless) Linux servers over port `22`. Through it, you can open interactive shells, run one-off commands, transfer files, harden access, and run full remote IDE sessions.

> **Scenario:** `abdullah` (Fedora client) connecting to `203.0.113.45` (aliased as `lab-server`).

---

## Quick Map of the Entire Module

```text
  [ Phase 1 ]            [ Phase 2 ]             [ Phase 3 ]            [ Phase 4 ]
  Connect & Alias   -->  Keys & Hardening   -->  Files & APIs      -->  Remote Dev
  ssh, known_hosts,      ssh-keygen,             scp, rsync,            Rider / VS Code
  ~/.ssh/config          authorized_keys,        curl                   & Cloud IDEs
                         sshd_config, agent
```

---

## Phase 1 — Connecting & Creating Shortcuts

### 1. Client-Server Architecture
* **`openssh-client`** runs on your Fedora machine (`abdullah`).
* **`openssh-server` (`sshd`)** listens on port **`22`** on the remote headless server (`203.0.113.45`).

### 2. Two-Way Trust (Two Types of Authentication)

```text
   CLIENT (Fedora)                                      SERVER (203.0.113.45)
  -----------------                                    -----------------------
   1. Server Auth:   <-- Is this the real server? ---   Host key fingerprint
      (saved in ~/.ssh/known_hosts)

   2. User Auth:     --- Who is abdullah? ---------->   Password OR SSH Key
```

* **Server Authentication:** Verifies you are talking to the real server (not an impostor) using its host key saved in **`~/.ssh/known_hosts`**.
* **User Authentication:** Verifies *who you are* using either a **password** or an **SSH key pair**.

### 3. First Login & One-Off Commands
* **Interactive login:** `ssh abdullah@203.0.113.45` — accept the host key warning (saved to `~/.ssh/known_hosts`), authenticate, and leave with `exit`.
* **One-off command:** `ssh abdullah@203.0.113.45 "uptime"` — runs the command remotely, prints the output locally, and disconnects immediately.

### 4. Client Aliases (`~/.ssh/config`)
* Define host shortcuts (`lab-server`), IP addresses, usernames, and ports in **`~/.ssh/config`** on your **Client**.
* Turns long commands into simply: `ssh lab-server`.

---

## Phase 2 — SSH Keys, Hardening & `ssh-agent`

### 5. Two Methods of User Authentication

| Method | Best For | Production Status |
| :--- | :--- | :--- |
| **Password** | Quick first login | Not preferred; usually **disabled** (brute-force risk) |
| **SSH Key Pair** | Daily use, servers, GitHub | Standard baseline (no password sent over the network) |

### 6. Generating & Deploying the Key Pair

```text
   [ ssh-keygen ] on Client (~/.ssh/)
         |
         +--> id_ed25519      (Private — SECRET, stays on Fedora, optional passphrase)
         |
         +--> id_ed25519.pub  (Public  — SHAREABLE)
                                    |
                          ssh-copy-id / manual paste
                                    v
                     Server: ~/.ssh/authorized_keys
```

* **Generate:** Run `ssh-keygen` on the **Client** (defaults to `Ed25519`; `RSA` and `ECDSA` are also common).
* **Deploy:** Copy `id_ed25519.pub` into **`~/.ssh/authorized_keys`** on the **Server** (via initial password login, sysadmin/USB, or `ssh-copy-id lab-server`).
* **Permissions:** Keep the Server side locked down with `chmod 700 ~/.ssh` and `chmod 600 ~/.ssh/authorized_keys`.
* **Fallback order:** On login, the Server checks `authorized_keys` first and sends a cryptographic challenge. If no matching key exists, it falls back to password login (if still enabled).

### 7. Hardening the Server (`/etc/ssh/sshd_config`)

| File | Machine | Purpose |
| :--- | :--- | :--- |
| `~/.ssh/config` | **Client** | Aliases & outgoing connection shortcuts |
| `/etc/ssh/sshd_config` | **Server** | System-wide rules for incoming connections |

* Commented lines (`#`) inside `sshd_config` show **default values**.
* After confirming key login works, edit with `sudo nano /etc/ssh/sshd_config`, uncomment `PasswordAuthentication`, and set **`PasswordAuthentication no`** (blocks passwords for *all* users).
* Other common controls: `Port`, `PermitRootLogin`, `AllowUsers`/`AllowGroups`, `Match` blocks, and `ClientAliveInterval`.
* **Always validate first:** Run `sudo sshd -t` (no output = valid), then `sudo systemctl restart sshd`. Keep your first terminal open while testing a second terminal so you don't lock yourself out.

### 8. Caching Your Key Passphrase (`ssh-agent`)
* Start the agent: `eval "$(ssh-agent -s)"`
* Load your key once: `ssh-add ~/.ssh/id_ed25519`
* Holds the decrypted key in **RAM** for your session so `ssh` and `git push` stop asking for the passphrase.
* Optional shortcut in `~/.ssh/config`: `AddKeysToAgent yes`.

---

## Phase 3 — Transferring Files & Calling APIs

### 9. File Transfer Over SSH (`scp` vs. `rsync`)
`scp` is part of OpenSSH, uses SFTP under the hood in modern versions, and reuses `~/.ssh/config` and your SSH keys automatically.

| Command / Tool | Behavior | Best For |
| :--- | :--- | :--- |
| `scp report.txt lab-server:/home/abdullah/` | Copies a single file (shows %, size, speed, time) | Quick single-file transfers |
| `scp -r project-folder/ lab-server:/home/abdullah/` | Blind recursive copy (re-sends every file every time) | One-time small folder copies |
| `rsync` | Delta transfer (sends only changed files/parts) | Repeated syncing of large folders |

### 10. Querying HTTP & REST APIs (`curl`)
* **`curl`** (client URL) talks to web servers and APIs across HTTP/HTTPS and other protocols (`man curl`).
* Unlike `wget` (saving files to disk), `curl` prints the **raw response** directly to the terminal—ideal for testing REST API endpoints (`GET`, `POST`, `PUT`, `DELETE`).

```bash
curl -X GET http://localhost:5000/api/students
```

---

## Phase 4 — Remote Development & Cloud Foundations

SSH is the core building block behind **remote IDEs** and **cloud computing**—splitting your workspace so your local machine stays lightweight while a remote server does the heavy work (no GUI needed on the server).

```text
   LOCAL MACHINE (Fedora)                REMOTE SERVER / CLOUD
  ------------------------              -----------------------
   Thin UI Client          <== SSH ==>   Headless Backend
   (display, keyboard)                   (code, SDKs, builds, debug)
```

* **Editors:** **JetBrains Rider** (Home screen / Toolbox / Gateway) and **VS Code (Remote - SSH)**.
* **Cloud equivalents:** **GitHub Codespaces**, **Microsoft Dev Box**, **Google Cloud Workstations**, and **Google Cloud Shell Editor**.