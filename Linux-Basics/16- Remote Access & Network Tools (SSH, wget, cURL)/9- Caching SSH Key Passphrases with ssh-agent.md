# Caching SSH Key Passphrases with `ssh-agent`

In Lesson 7, we noted that setting a **passphrase** on your private key (`id_ed25519`) protects it locally if someone ever steals the file from your disk. The trade-off is friction: every time you run `ssh lab-server` or `git push` over SSH, your Client asks you to type that passphrase again.

**`ssh-agent`** solves this annoyance without removing the security of the passphrase. It runs quietly in the background for your session so you only unlock your private key **once**.

---

## Our Scenario

* **Client (You):** `abdullah` sitting at a Fedora workstation with a passphrase-protected private key (`~/.ssh/id_ed25519`).
* **Server (Remote Machine):** A headless Linux server located at `203.0.113.45` (configured as `lab-server` in `~/.ssh/config`)—or a service like GitHub using SSH URLs.

---

## 1. How `ssh-agent` Works

A common misconception is that `ssh-agent` saves your raw passphrase on disk. In reality:

1. You unlock your private key **once** using `ssh-add`.
2. `ssh-agent` decrypts the key using your passphrase and holds the **decrypted key in memory (RAM)** for the duration of your session.
3. Every time you connect to `lab-server` or push to GitHub, your SSH client asks `ssh-agent` to sign the authentication challenge instead of prompting you.
4. When you log out or reboot, the cached key is cleared from memory automatically.

Your encrypted key file on disk (`~/.ssh/id_ed25519`) remains protected the entire time.

---

## 2. Starting `ssh-agent` and Loading Your Key

First, check whether an agent is already running in your shell session:

```bash
echo "$SSH_AUTH_SOCK"
```

* If it prints a socket path (for example, `/run/user/1000/ssh-agent.socket`), an agent is already running.
* If it prints nothing, start a new agent for the current shell:

```bash
eval "$(ssh-agent -s)"
```

```text
Agent pid 4821
```

Now load your private key into the agent and enter your passphrase once:

```bash
ssh-add ~/.ssh/id_ed25519
```

```text
Enter passphrase for /home/abdullah/.ssh/id_ed25519:
Identity added: /home/abdullah/.ssh/id_ed25519 (abdullah@fedora)
```

From this point forward, running `ssh lab-server`, `ssh lab-server "uptime"`, or `git push` will authenticate silently without asking for the passphrase again.

---

## 3. Useful `ssh-add` Commands

| Command | Purpose |
| :--- | :--- |
| `ssh-add -l` | List fingerprints of keys currently cached in `ssh-agent` |
| `ssh-add -d ~/.ssh/id_ed25519` | Remove a specific key from the agent |
| `ssh-add -D` | Remove **all** cached keys from the agent |
| `ssh-add -t 1h ~/.ssh/id_ed25519` | Load a key with a timeout (automatically unloads after 1 hour) |

---

## 4. Optional Shortcut in `~/.ssh/config`

To avoid running `ssh-add` manually every time you connect to a new server, you can tell SSH to automatically add the key to your running agent the first time it is used:

```sshconfig
Host *
  AddKeysToAgent yes
```

Add this to `~/.ssh/config` (covered in Lesson 5). On your first connection in a session, SSH will still ask for your passphrase once—and automatically cache the key in `ssh-agent` for the rest of the session.
