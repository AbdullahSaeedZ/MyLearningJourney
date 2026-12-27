# First SSH Connection, Server Trust (`known_hosts`), and Interactive Sessions

In the previous lesson, we covered the two-way trust problem in SSH: **Server Authentication** (mandatory, always using host keys) and **User Authentication** (mandatory, choosing either a password or an SSH key pair).

With that model in place, it is time to walk through the complete lifecycle of an interactive SSH session—from checking that the server is listening, to accepting its identity for the first time, logging in, disconnecting cleanly, and reconnecting a second time.

---

## Our Scenario

* **Client (You):** `abdullah` sitting at a Fedora workstation.
* **Server (Remote Machine):** A headless Linux server located at `203.0.113.45`.

> **Testing locally on Fedora:** Using `localhost` (`127.0.0.1`) lets your Fedora machine play **both roles at once**—your terminal acts as the **Client** connecting over the loopback address to its own local `sshd` **Server**. Every prompt and file behaves the exact same way as connecting to a remote IP.

---

## 1. Verify the SSH Daemon on the Server

Before `abdullah` can connect to anything, the **Server** must have the OpenSSH server daemon running and listening on port `22`.

```bash
sudo systemctl status sshd
```

If it is installed but not running yet on a local Fedora lab machine, start it first:

```bash
sudo dnf install openssh-server
sudo systemctl start sshd
```

* **Fedora / RHEL note:** The daemon service is named **`sshd`** (`systemctl status sshd`). Trying `systemctl status ssh` will return `Unit ssh.service could not be found.`
* **Debian / Ubuntu note:** The service is typically named **`ssh`** (`systemctl status ssh`).

Once `sshd` shows **`active (running)`**, the Server is ready to accept incoming connections.

---

## 2. The First Connection & Server Trust Warning

Back at the **Client** terminal, `abdullah` starts the connection by providing the target username and server address:

```bash
ssh abdullah@203.0.113.45
```

*(For a local loopback lab, this becomes `ssh abdullah@localhost`.)*

As soon as the request reaches `203.0.113.45`, the Server sends back its public host key. Because this is the **very first time** `abdullah`'s Client has contacted `203.0.113.45`, it has no saved record to compare against. SSH pauses before asking for a password and prints a trust warning:

```text
The authenticity of host '203.0.113.45 (203.0.113.45)' can't be established.
ED25519 key fingerprint is SHA256:x7K9mP2vQ8rL1nB5tW3yF6jH4cD0zA9eU2iO8pV5sM1.
This key is not known by any other names.
Are you sure you want to continue connecting (yes/no/[fingerprint])?
```

What each line means:
* **Line 1:** The Client has never seen this host before, so it cannot guarantee it is not an imposter (Man-in-the-Middle attack).
* **Line 2:** The **fingerprint**—a short, readable hash representing the Server's public host key. In high-security environments, you verify this string against the server console or hosting dashboard before trusting it.
* **Line 3–4:** SSH waits for explicit confirmation. Typing **`yes`** (the full word, not just `y`) tells your Client to trust this key and remember it for future connections.

---

## 3. User Authentication & Entering the Shell

Once `abdullah` types `yes` and presses Enter, the Client records the server's host key and moves straight to **User Authentication**:

```text
Warning: Permanently added '203.0.113.45' (ED25519) to the list of known hosts.
abdullah@203.0.113.45's password:
```

As `abdullah` types his password, **no characters or dots appear on screen**. This is normal Linux security behavior—it hides the password length. After pressing Enter with the correct password, the terminal prompt changes to reflect the remote machine:

```text
[abdullah@server ~]$
```

Every command typed from this moment forward runs on **`203.0.113.45`**, not on the local Fedora workstation. You can confirm this with:

```bash
hostname
whoami
```

---

## 4. Ending the Session

To close the interactive SSH session cleanly and return to the local **Client** terminal, run:

```bash
exit
```

SSH prints a confirmation and returns your normal local prompt:

```text
logout
Connection to 203.0.113.45 closed.
```

---

## 5. What Changed on the Client (`~/.ssh/known_hosts`)

Before reconnecting, `abdullah` inspects his Client's `~/.ssh/` directory:

```bash
ls -la ~/.ssh/
```

A new file is now present: **`known_hosts`**. Looking inside reveals a line tying the Server address to its public host key:

```text
cat ~/.ssh/known_hosts
```

```text
203.0.113.45 ssh-ed25519 AAAAC3NzaC1lZDI1NTE5AAAAIMk9pQ2vR7wL4xB1tY8nF3jH6cD5zA0eU9iO2pV8sK4mT
```

*(Note: On modern configurations with `HashKnownHosts` enabled, the IP/hostname at the start of the line appears as a hashed string starting with `|1|` instead of plain text.)*

---

## 6. Reconnecting a Second Time

When `abdullah` runs the exact same connection command again:

```bash
ssh abdullah@203.0.113.45
```

This time, **there is no authenticity warning**. The Client compares the host key presented by `203.0.113.45` against the entry stored in `~/.ssh/known_hosts`, confirms they match silently in the background, and jumps straight to the password prompt:

```text
abdullah@203.0.113.45's password:
```

That completes the full interactive SSH lifecycle.

*(Optional local cleanup: If testing with `localhost`, stop the daemon when finished so it is not left running unnecessarily: `sudo systemctl stop sshd`.)*

---

In the next lesson, we look at how to use SSH **without** opening an interactive shell—sending a single one-off command to the Server and receiving the output directly in the Client terminal.