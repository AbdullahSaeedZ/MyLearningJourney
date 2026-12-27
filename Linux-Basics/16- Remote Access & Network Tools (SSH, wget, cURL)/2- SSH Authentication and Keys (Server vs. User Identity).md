# SSH Authentication and Keys (Server vs. User Identity)

In the previous lesson, we established the client-server architecture of SSH: a **Client** initiates an encrypted connection over port `22` to a **Server** running the `sshd` daemon.

Encryption alone, however, does not solve the core problem of talking over an untrusted network. An attacker can encrypt their traffic just as easily as a legitimate server can. Before any shell session opens, SSH has to solve a **two-way trust problem**:

1. **Can the Client trust the Server?** (Am I actually talking to the real machine, or an imposter?)
2. **Can the Server trust the Client?** (Is this person actually allowed to log in?)

This process of verifying identity is called **authentication**. **Both sides must be authenticated** before a session opens. Understanding these two mandatory checks—and which keys belong to which side—makes every SSH prompt and configuration file predictable.

---

## Our Scenario

To keep roles clear throughout this module, every example follows the same story:

* **Client (You):** `abdullah` sitting at a Fedora workstation.
* **Server (Remote Machine):** A headless Linux server located at `203.0.113.45` (an official documentation-only IP address used here as a stand-in for any real server).

Whenever testing locally using `localhost` (`127.0.0.1`), the Fedora machine simply plays **both roles at once**—your terminal acts as the **Client** connecting over the loopback interface to its own local `sshd` **Server**.

---

## 1. Server Authentication (Mandatory — Host Keys)

**Question answered:** *"Is `203.0.113.45` genuinely the server I intend to reach?"*

Imagine `abdullah` sits down at his Fedora terminal for the first time and wants to manage his remote server. He types the command to connect by entering the server's IP address (`203.0.113.45`).

Over the open internet, there is nothing stopping an attacker sitting between `abdullah`'s laptop and the network from intercepting that request and pretending to be `203.0.113.45`. This is called a **Man-in-the-Middle (MITM) attack**.

To prevent this, every SSH server carries a built-in set of cryptographic **host keys** (generated automatically when `openssh-server` is installed). **Server authentication is mandatory and always uses host keys**—you do not choose a different method for it.

Here is how the story unfolds step by step:

* **The First Connection:** `abdullah` starts connecting by entering `ssh abdullah@203.0.113.45`. As soon as the request reaches `203.0.113.45`, the server responds by presenting its public host key. Because this is the very first time `abdullah`'s Fedora client has ever talked to `203.0.113.45`, it has no past record to compare that key against. Instead of letting the connection continue blindly, SSH pauses, shows `abdullah` the server's **host key fingerprint** (a short, readable hash of the server's public key), and asks: *Are you sure you actually trust this machine?*
* **Saving the Server's Identity:** Once `abdullah` confirms with `yes`, his Client records `203.0.113.45` along with its public host key inside **`~/.ssh/known_hosts`**.
* **Every Connection After That:** The next day, `abdullah` runs `ssh abdullah@203.0.113.45` again. The server hands over its host key just like before, and `abdullah`'s Client silently checks `~/.ssh/known_hosts`. Because the key matches what was saved on day one, there is no warning—the Client trusts the server and moves straight to the next step. If the key suddenly *does not* match, SSH blocks the connection with a loud security warning, because either the server was rebuilt or someone is intercepting the traffic.

---

## 2. User Authentication (Mandatory — Choose Password or Key Pair)

**Question answered:** *"Who is `abdullah`, and is he allowed to log in to `203.0.113.45`?"*

Now that `abdullah`'s Client trusts `203.0.113.45`, the server flips the question around and requires `abdullah` to prove *his* identity before opening a terminal shell.

**User authentication is mandatory**—you cannot skip proving who you are. What *is* a choice is the **method** used (configured by the server administrator). The two most common methods are:

### Method A: Password Authentication
* **How it unfolds:** The server asks `abdullah` for the password tied to his Linux account on `203.0.113.45`. Once he types the right password, the shell opens.
* **Pros:** Simple; requires zero setup.
* **Cons:** Vulnerable to brute-force guessing and weak passwords. Many cloud providers disable password login completely by default.

### Method B: SSH Key Pair Authentication
* **How it unfolds:** Instead of typing a password across the network, `abdullah` uses a mathematically linked **key pair**:
    * **Private Key (`id_ed25519`):** Lives strictly on `abdullah`'s **Client** (Fedora) machine. Never leave it on a server, never share it, and never push it to Git. Think of it as a physical key that never leaves your pocket.
    * **Public Key (`id_ed25519.pub`):** Safe to share. Ahead of time, this key is placed on the **Server** (`203.0.113.45`) inside **`~/.ssh/authorized_keys`**. Think of it as the matching padlock installed on the server's door.
* When `abdullah` connects, the server looks inside `authorized_keys`, finds his public key, and sends a mathematical challenge that **only** the matching private key on his Fedora machine can solve. His Client solves it automatically in the background, and the server lets him straight in without ever asking for a password.

---

## Server Keys vs. User Keys at a Glance

| Feature | Server Host Keys | User Key Pairs |
| :--- | :--- | :--- |
| **Direction of trust** | Proves the **Server** to the Client | Proves the **Client (user)** to the Server |
| **Check mandatory?** | **Yes** — happens automatically on every SSH connection | **Yes** — user auth is mandatory (choosing *keys* over a *password* is what is optional) |
| **Threat prevented** | Man-in-the-Middle (MITM) spoofing | Unauthorized logins / brute-force attacks |
| **Where the public key is stored** | Inside the **Client's** `~/.ssh/known_hosts` | Inside the **Server's** `~/.ssh/authorized_keys` |
| **Key name examples** | System-generated under `/etc/ssh/` | `id_ed25519` (private) & `id_ed25519.pub` (public) |

---

## 3. Inside the `~/.ssh/` Directory

Both Client and Server store user-level SSH files inside the hidden `~/.ssh/` directory. What appears inside depends on which role that machine has been playing:

```text
~/.ssh/
├── id_ed25519          # Client private key (secret — never share or commit)
├── id_ed25519.pub      # Client public key (safe to share / upload to GitHub or servers)
├── known_hosts         # Servers YOUR Client has already trusted and saved
└── authorized_keys     # Public keys allowed to log IN to this machine as your user
```

* On a machine that only acts as a **Client** (for example, connecting outward to GitHub with `id_ed25519`), you will see key files (`id_ed25519`, `id_ed25519.pub`) and `known_hosts`, while **`authorized_keys` may not even exist yet**.
* On a machine configured to accept **incoming key-based logins** as a **Server** (such as a cloud VM), it will have an **`authorized_keys`** file containing the public keys of allowed users.

With the full two-way trust story clear, the next lesson walks through `abdullah`'s first live interactive SSH connection—from checking the `sshd` daemon and accepting the host key prompt to logging out and reconnecting cleanly.