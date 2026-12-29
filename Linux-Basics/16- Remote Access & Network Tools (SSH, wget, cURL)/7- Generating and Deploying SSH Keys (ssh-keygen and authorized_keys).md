# Generating and Deploying SSH Keys (`ssh-keygen` and `authorized_keys`)

In the previous lesson, we covered the theory behind SSH key pairs: `ssh-keygen` creates a private and public key on the Client, only the public key goes to the Server, and the Server uses a cryptographic challenge to verify identity without needing a password.

Now it is time to run through the practical workflow step by step—generating a key pair, copying the public key to the Server, testing passwordless login, and seeing how SSH falls back to passwords when no matching key is present.

---

## Our Scenario

* **Client (You):** `abdullah` sitting at a Fedora workstation.
* **Server (Remote Machine):** A headless Linux server at `203.0.113.45` (configured as `lab-server` in `~/.ssh/config` from Lesson 5).

> **Testing locally on Fedora:** With `sshd` running (`sudo systemctl start sshd`), your Fedora machine acts as both Client and Server when targeting `localhost`.

---

## 1. Generating the Key Pair (`ssh-keygen`)

Run `ssh-keygen` on the **Client** machine (you do not need `sudo`):

```bash
ssh-keygen
```

*(By default, modern OpenSSH typically generates an **Ed25519** key pair; older versions default to **RSA**. You can explicitly pick an algorithm with `-t`, such as `ssh-keygen -t ed25519` or `ssh-keygen -t rsa -b 4096`.)*

### Common Key Algorithms
* **`Ed25519`:** Modern default—faster, shorter keys, and strong security.
* **`RSA`:** Widely compatible with older systems and servers (typically used with 3072 or 4096 bits).
* **`ECDSA`:** Elliptic-curve alternative supported by most modern clients and servers.

### Walking Through the Prompts

```text
Generating public/private ed25519 key pair.
Enter file in which to save the key (/home/abdullah/.ssh/id_ed25519):
```
Press **Enter** to accept the default location inside `~/.ssh/`.

Next, `ssh-keygen` asks for a **passphrase**:

```text
Enter passphrase (empty for no passphrase):
Enter same passphrase again:
```

* **What the passphrase does:** It encrypts your **private key locally** on your Fedora disk. Even if someone steals your `id_ed25519` file, they cannot use it without knowing this passphrase.
* **Important distinction:** This passphrase is **not** your server's Linux account password, and it is not sent over the network. (If you ever push to GitHub over SSH and get prompted for a "password" every time, it is usually SSH asking for this local key passphrase—which `ssh-agent` can cache for your session.)
* For quick local practice, leaving it empty skips the prompt. For real servers and GitHub keys, setting a strong passphrase is best practice.

Once finished, `ssh-keygen` prints the key location, fingerprint, and randomart image.

---

## 2. Inspecting the Generated Keys

List the contents of `~/.ssh/` on your **Client**:

```bash
ls -la ~/.ssh/
```

You will now see two matching files (alongside `config` and `known_hosts` from earlier lessons):

```text
id_ed25519          # Private key — keep secret (permissions: 600)
id_ed25519.pub      # Public key — safe to share (permissions: 644)
```

View the **public key** with `cat`:

```bash
cat ~/.ssh/id_ed25519.pub
```

```text
ssh-ed25519 AAAAC3NzaC1lZDI1NTE5AAAAIK9xR4mP2vQ8wL1nB5tW3yF6jH4cD0zA9eU2iO8pV5sM1 abdullah@fedora
```

Copy that entire single line—starting from `ssh-ed25519` all the way to `abdullah@fedora`.

> **Security rule:** Treat `id_ed25519` (no `.pub`) like a house key. Do not paste it in chats, do not email it, and never commit it to a Git repository. Only `id_ed25519.pub` leaves your machine.

---

## 3. Moving the Public Key to the Server (`authorized_keys`)

Before key-based login can work, `abdullah`'s public key needs to live inside **`~/.ssh/authorized_keys`** on the **Server** (`203.0.113.45`).

In real-world operations, there are several ways to deliver that public key depending on the environment:
1. **First login with a password:** Connect once using your password and paste the public key into `~/.ssh/authorized_keys`.
2. **Sending it to a system administrator:** Email or message the `.pub` file to the admin, who adds it to the server for you.
3. **Physical access:** Copy the `.pub` file onto a USB flash drive, plug it into the server on-site, and place it inside `authorized_keys`.

### Clarifying `authorized_keys` on Client vs. Server
You might see an `authorized_keys` file on **both** machines. That is normal—any Linux machine can act as a Client in one moment and as a Server in another. Because we are connecting **to** `203.0.113.45`, we put the key in the **Server's** `~/.ssh/authorized_keys`.

### Method A: Manual Setup (Log In and Paste)

1. Connect to the Server using your password:
   ```bash
   ssh lab-server
   ```
2. Ensure `~/.ssh` exists with the right permissions, then append your public key to `~/.ssh/authorized_keys`:
   ```bash
   mkdir -p ~/.ssh
   chmod 700 ~/.ssh
   nano ~/.ssh/authorized_keys
   ```
   Paste the `ssh-ed25519 AAAAC3... abdullah@fedora` line on its own line, save, and exit.
3. Lock down the file permissions (OpenSSH generally refuses to use `authorized_keys` if other users can write to it):
   ```bash
   chmod 600 ~/.ssh/authorized_keys
   ```

### Method B: The Fast Built-In Shortcut (`ssh-copy-id`)

When password login is still enabled, OpenSSH provides a single command that automates all three manual steps above:

```bash
ssh-copy-id lab-server
```

It asks for your Server password once, creates `~/.ssh` and `authorized_keys` if needed, sets the proper permissions, and appends your public key cleanly.

---

## 4. Testing Key-Based Login & Fallback Behavior

Disconnect from the Server if you are still logged in:

```bash
exit
```

Now connect again using the alias from Lesson 5:

```bash
ssh lab-server
```

If you left the key passphrase blank, you drop straight into `[abdullah@server ~]$` with **no Server password prompt**. If you set a passphrase, SSH prompts only for your **local key passphrase** (and not the Server's account password).

### What Happens Behind the Scenes (Fallback Order)
When `abdullah` initiates a connection, the Server follows this order:
1. It checks `~/.ssh/authorized_keys` for a public key matching the Client's offered key.
2. **Match found:** It runs the challenge-signature verification and logs `abdullah` in immediately.
3. **No match found (or no key offered):** It **falls back to password login** and prompts for the Linux account password.

---

## 5. Where This Leads

Right now, key-based login works—but password authentication is **still turned on** as a fallback. That means attackers can still attempt brute-force password guesses against port `22`.

In the next lesson, we move to the Server's own configuration file (**`/etc/ssh/sshd_config`**) to control authentication methods and disable password login completely so only SSH keys are accepted.