# How SSH Key Pairs Work (Public vs. Private Keys and `ssh-keygen`)

In Lesson 2, we established that SSH requires **both** sides to authenticate before opening a shell: **Server Authentication** (host keys stored in `~/.ssh/known_hosts`) and **User Authentication** (password or SSH key pair). In Lesson 5, we added the `~/.ssh/config` file to replace long connection strings with short aliases like `lab-server`.

In real production environments, passwords are generally avoided for SSH logins. They can be guessed, leaked, or brute-forced—and they cannot be used safely inside automated scripts without exposing credentials. The standard baseline for user authentication is **SSH key pair authentication**. Larger organizations sometimes layer SSH certificates on top of this, but key pairs are the foundation everything else builds on.

---

## Our Scenario

* **Client (You):** `abdullah` sitting at a Fedora workstation.
* **Server (Remote Machine):** A headless Linux server located at `203.0.113.45` (configured as `lab-server` in `~/.ssh/config`).

---

## 1. Generating a Key Pair (`ssh-keygen`)

OpenSSH ships with a built-in utility called **`ssh-keygen`**. You run it **manually ahead of time** on your **Client** machine—it does not run automatically when you type `ssh`.

When executed, `ssh-keygen` creates a mathematically linked pair of files inside `~/.ssh/`:

* **Private Key (`id_ed25519`):** Secret. Stays strictly on `abdullah`'s Fedora **Client** machine. Never upload it to a server, share it, or commit it to Git.
* **Public Key (`id_ed25519.pub`):** Safe to share. This is the only file you copy over to remote servers (or upload to platforms like GitHub).

```text
  CLIENT (Fedora PC)                                  SERVER (203.0.113.45)
+-----------------------+                           +-----------------------+
|   $ ssh-keygen        |                           |                       |
|         |             |                           |                       |
|    +----+----+        |                           |                       |
|    |         |        |                           |                       |
|    v         v        |                           |                       |
| [Private]  [Public]   |    Copy PUBLIC key only   |  ~/.ssh/              |
| id_ed25519 id_ed25519 | ------------------------> |  authorized_keys      |
|            .pub       |                           |  (contains public key)|
| (STAYS ON             |                           |                       |
|  CLIENT)              |                           |                       |
+-----------------------+                           +-----------------------+
```

---

## 2. How Key-Based Login Actually Works

Once `abdullah`'s **public key** (`id_ed25519.pub`) is saved inside `~/.ssh/authorized_keys` on the Server (`203.0.113.45`), logging in no longer requires a password.

Instead, the Server verifies identity using a **cryptographic challenge**:

```text
  CLIENT (abdullah)                                   SERVER (203.0.113.45)
+-----------------------+                           +-----------------------+
|                       |  1. ssh lab-server        |                       |
|                       | ------------------------> | Checks                |
|                       |                           | ~/.ssh/authorized_keys|
|                       |                           |                       |
|                       |  2. Sends random          |                       |
|                       |     challenge message     |                       |
|                       | <------------------------ |                       |
|                       |                           |                       |
| Signs challenge with  |                           |                       |
| PRIVATE key           |                           |                       |
| (id_ed25519)          |                           |                       |
|                       |  3. Sends signature back  |                       |
|                       | ------------------------> | Verifies signature    |
|                       |                           | using PUBLIC key      |
|                       |                           |                       |
|                       |  4. Access granted        |                       |
|  [abdullah@server]$   | <------------------------ | Opens shell session   |
+-----------------------+                           +-----------------------+
```

Key takeaways from this flow:
* **The private key never travels over the network.** Only the mathematical proof (signature) is sent back to the Server.
* **No password is required.** Even if someone intercepts the network traffic, they cannot reuse the challenge or reverse-engineer `id_ed25519` from `id_ed25519.pub`.
* *(Mental model note: This process is sometimes informally described as "the server encrypts a message with the public key and the client decrypts it with the private key." In modern OpenSSH, the client technically **signs** a challenge with the private key and the server **verifies** it with the public key—either way, only the holder of the matching private key can pass the test.)*

---

## 3. Keys Belong to Users, Not Machines

A single Linux server can easily store dozens or even thousands of public keys inside `authorized_keys` files. That is because **SSH keys are tied to individual user accounts, not to physical laptops**.

* If **one Fedora laptop** is shared by **4 different user accounts** (`abdullah`, `dev1`, `dev2`, `admin`), each user generates their own key pair inside their own `~/.ssh/` directory.
* That results in **4 separate key pairs**, and if all 4 users need access to `203.0.113.45`, **4 different public keys** are stored on the Server.
* Conversely, if `abdullah` uses one laptop and connects to 10 different servers, he can copy the **same** public key (`id_ed25519.pub`) to all 10 servers while keeping his single private key (`id_ed25519`) safe on his Fedora machine.

---

With the theory and flow of public/private key pairs clear, the next lesson walks through the hands-on workflow: generating a key pair with `ssh-keygen`, deploying the public key to the Server, and testing passwordless login with the `lab-server` alias.