# What Is SSH? (Client-Server Model and OpenSSH)

Most Linux servers—whether they live in a cloud data center, a company rack, or another room—do not have a monitor, keyboard, or mouse plugged into them. They run headless, which means you need a way to open a terminal on that remote machine from your own computer.

> **What Does "Headless" Mean?**  
> A **headless** machine is a computer or server that runs without a monitor, keyboard, mouse, or graphical desktop interface (GUI). Because there is no screen attached to interact with locally, administrators manage it entirely over the network—most commonly through a remote terminal session like **SSH**.

**SSH** (**Secure Shell**) solves that problem. It is a network protocol that lets you securely connect to a remote Linux machine's **shell** from almost any device (Linux, Windows, or macOS).

---

## 1. The Core Idea: A Remote Shell

When you connect to a Linux server using SSH, a terminal prompt appears on your screen—but it is **not** running on your local computer. Every command you type is sent encrypted over the network, executed on the remote machine, and the output is sent right back to your screen.

```text
 ┌────────────────┐                                ┌─────────────────────────┐
 │   Your Device  │ ─────────── SSH ─────────────► │      Linux Server       │
 │    (Client)    │         (Port 22 by            │    ┌───────────────┐    │
 │                │          default)              │    │  > _ Shell    │    │
 │   [ Laptop ]   │ ◄───── Encrypted Output ────── │    └───────────────┘    │
 └────────────────┘                                └─────────────────────────┘
```

Because SSH is a **protocol** (a set of rules for communication), it works just like other network protocols you already know:
- **HTTP** defines how web browsers talk to web servers (like Apache or Nginx).
- **FTP** defines how file transfer clients talk to file servers.
- **SSH** defines how a terminal client talks to a remote shell server.

That comparison raises a practical question: **if HTTP requires a web server on one end and a browser on the other, what software actually uses the SSH protocol?**

---

## 2. The Client-Server Model & OpenSSH

SSH follows a **client-server** architecture, meaning two different programs are involved:
- **The Client (Your Machine):** The computer you sit in front of. It runs an **SSH client** program to initiate the connection (the gateway to the remote machine).
- **The Server (Remote Machine):** The Linux machine you want to control. It runs an **SSH server** service in the background, listening for incoming connections.

On Linux, the standard package suite that implements SSH is **OpenSSH**, which is split into two parts:

```text
┌────────────────────┬─────────────────────────┬────────────────────────────────────────┐
│ Component          │ Runs On                 │ Notes                                  │
├────────────────────┼─────────────────────────┼────────────────────────────────────────┤
│ openssh-client     │ Your local machine      │ Gives you the `ssh` command. Usually   │
│                    │ (Client)                │ pre-installed on modern Linux distros. │
├────────────────────┼─────────────────────────┼────────────────────────────────────────┤
│ openssh-server     │ Remote Linux machine    │ Runs the `sshd` background service     │
│                    │ (Server)                │ that listens for connections.          │
└────────────────────┴─────────────────────────┴────────────────────────────────────────┘
```

*(Other operating systems have their own clients too—for example, **PuTTY** is a classic SSH client on Windows, though modern Windows and macOS also ship with OpenSSH built in.)*

Now that both machines have the right software, **how does the SSH client actually know where to knock—and how does the server know you're allowed in?**

---

## 3. Ports, Addresses, and Credentials

To establish an SSH connection, you need three pieces of information:

1. **The Server Address (IP or Domain Name):**
    - If the server has a domain name (DNS record), you can use it (e.g., `server.example.com`).
    - Otherwise—such as on a local home network or a fresh cloud server—you use its raw **IP address** (e.g., `192.168.1.50`).

2. **The Port (`22` by default):**  
   Just as a building has numbered doors for different services, network servers use **ports**. By default, `sshd` listens on **port `22`**. Administrators can change it to a custom port at any time for convenience or to reduce automated bot noise.

3. **Account Credentials:**  
   You must authenticate as a valid user account on the remote machine—typically using a **username and password** (or, in more secure setups, an **SSH key pair**).

---

## Key Takeaways

- **SSH (Secure Shell):** An encrypted network protocol that gives you a remote terminal session where every command executes on the remote server.
- **Client-Server Model:** Your device runs the **client** (`openssh-client` / `ssh`), and the target machine runs the **server** (`openssh-server` / `sshd`).
- **Default Port:** SSH listens on **port `22`** by default, though it can be changed.
- **What You Need to Connect:** A **username**, **password** (or SSH key), and the server's **IP address** or **domain name**.