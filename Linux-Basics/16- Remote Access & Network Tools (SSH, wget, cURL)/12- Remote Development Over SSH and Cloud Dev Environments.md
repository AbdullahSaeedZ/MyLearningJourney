# Remote Development Over SSH and Cloud Dev Environments

Throughout this module, you have learned how to work with remote Linux servers over SSH—setting up aliases in `~/.ssh/config`, authenticating with key pairs, hardening `/etc/ssh/sshd_config`, caching keys with `ssh-agent`, copying files with `scp`, and calling endpoints with `curl`.

Those exact habits are also the gateway to a much bigger world: **cloud computing**. At its core, cloud computing simply means using someone else's remote servers over the network instead of relying on your own local hardware. Large cloud platforms add layers of orchestration, scaling, and networking that we do not need to dive into right now, yet they run on the same fundamentals you just practiced. One of the most practical examples of this concept for a developer is **remote IDE development**.

---

## Our Scenario

* **Local Client (Thin UI):** `abdullah` working on a Fedora workstation.
* **Remote Server (Backend Host):** A headless Linux server located at `203.0.113.45` (configured as `lab-server` in `~/.ssh/config`, with SSH key authentication already set up).

---

## 1. The Core Idea: Thin Client + Remote Backend

Remote development splits your IDE into two separate parts communicating over SSH:

```text
  LOCAL MACHINE (Fedora PC)                         REMOTE SERVER (203.0.113.45)
+---------------------------+                     +---------------------------+
|                           |    Encrypted SSH    |                           |
|   Lightweight UI Client   | <=================> |    Headless IDE Backend   |
|  (display, keys, editor)  |                     | (indexing, builds, debug) |
|                           |                     |   Source code & SDKs      |
+---------------------------+                     +---------------------------+
```

* **Local machine:** Acts as a lightweight graphical window—handling the display, keyboard input, shortcuts, and theme.
* **Remote server:** Hosts the source code, SDKs, compilers, and debugger, and performs all heavy work (indexing, analyzing, building, running, and testing).

Why developers use this model:
* **Stronger hardware on demand:** A modest laptop can work comfortably on large codebases hosted on a high-CPU, high-RAM remote machine.
* **No local source code needed:** Sensitive repositories stay on the server instead of sitting on a portable laptop.
* **Consistent environments:** Everyone on a team can build and run against the same remote OS and toolchain.

> **Common myth:** Remote development over SSH does **not** require a graphical user interface (GUI), desktop environment, or full IDE window installed on the remote server. The remote host stays completely headless—only the lightweight UI renders on your local machine.

---

## 2. How to Do It in JetBrains Rider

JetBrains Rider supports remote development over SSH using the exact same `~/.ssh/config` aliases and SSH keys configured earlier in this module. You can start a session in three ways:

* **Directly in JetBrains Rider:** Click **Connect to Remote** on the Rider Home screen (or go to `File | Connect to Remote` in the top menu), select the **SSH** tab, and choose your host.
* **JetBrains Toolbox App:** Connect to remote SSH hosts across Linux, macOS, and Windows.
* **JetBrains Gateway:** A standalone launcher for connecting to remote Linux servers over SSH or to managed dev environments.

What happens when you connect:
1. Rider connects over SSH using your existing credentials or key pair (with the option to parse `~/.ssh/config` directly).
2. It downloads and starts a matching headless **Rider backend** on the remote Linux server.
3. Your local machine opens the matching thin client interface connected to that backend, so typing, navigating, building, and debugging feel close to local work.
4. When choosing a project for Rider on the remote host, point it to the solution file (`.sln`) path.

Starting with JetBrains 2026.3, remote sessions can be started and managed directly inside the IDE, and native OpenSSH support is available as an option alongside JetBrains' built-in SSH implementation.

---

## 3. Other Editors and Cloud Dev Environments

The thin-client/remote-backend model is not unique to JetBrains Rider—major editors and tech companies offer the same architecture:

* **Visual Studio Code (Remote - SSH):** Uses the same split design via an extension. You install VS Code locally, and when you connect over SSH, it automatically deploys a headless backend server on the remote Linux machine (no GUI required on the server).
* **GitHub Codespaces (Microsoft):** Instant, Linux-native, containerized development environments spun up directly from a Git repository and accessed from a browser or local VS Code.
* **Microsoft Dev Box:** Managed cloud workstations geared toward enterprise teams that need persistent Windows development machines.
* **Google Cloud Workstations:** Managed cloud development environments accessible from a browser or local IDE, supporting Code OSS and JetBrains IDEs.
* **Google Cloud Shell Editor:** A browser-based Code OSS editor attached to a temporary Linux VM for quick cloud work. *(Note: Google's Firebase Studio preview is sunsetting on March 22, 2027, so Cloud Workstations and Cloud Shell Editor are the durable Google examples.)*