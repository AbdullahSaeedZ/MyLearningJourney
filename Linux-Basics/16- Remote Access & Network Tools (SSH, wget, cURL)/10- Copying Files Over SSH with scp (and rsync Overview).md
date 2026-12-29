# Copying Files Over SSH with `scp` (and `rsync` Overview)

In the earlier lessons, we focused on logging in to a remote server, running commands, creating aliases in `~/.ssh/config`, and authenticating with SSH keys. Another everyday task over that same encrypted connection is **transferring files** between your local machine and a remote server.

Two common tools handle this in Linux administration: **`scp`** and **`rsync`**.

---

## Our Scenario

* **Client (You):** `abdullah` sitting at a Fedora workstation with an existing file named `report.txt` and a folder named `project-folder/`.
* **Server (Remote Machine):** A headless Linux server located at `203.0.113.45` (configured as `lab-server` in `~/.ssh/config`, with SSH key authentication already set up).

---

## 1. What `scp` Is

**`scp`** (Secure Copy) is a built-in utility shipped as part of **OpenSSH**—right alongside `ssh`, `ssh-keygen`, and `ssh-agent`.

* Because it belongs to OpenSSH, it automatically reads your **`~/.ssh/config`** aliases and uses your existing **SSH key pair** (and `ssh-agent`, if loaded).
* In modern OpenSSH versions (9.0 and newer), `scp` uses the **SFTP** (Secure File Transfer Protocol) protocol under the hood over the same encrypted SSH channel.

---

## 2. Copying a Single File to a Server

Assuming `report.txt` already exists in your current directory on Fedora, copy it to `abdullah`'s home directory on the Server with:

```bash
scp report.txt lab-server:/home/abdullah/
```

Notice the **single colon (`:`)** separating the host alias from the destination path:
* **`report.txt`:** The local file to copy.
* **`lab-server`:** The alias from `~/.ssh/config` (you could also write `abdullah@203.0.113.45` if no alias exists).
* **`/home/abdullah/`:** The destination directory on the remote Server.

*(For local lab testing with `sshd` running, replace `lab-server` with `abdullah@localhost`.)*

### Reading the Output

Because SSH keys are already configured, `scp` does not prompt for a password. It transfers the file and displays progress information:

```text
report.txt                                  100%   24KB   1.2MB/s   00:00
```

* **`100%`:** Transfer completion percentage.
* **`24KB`:** Size of the transferred file.
* **`1.2MB/s`:** Transfer speed.
* **`00:00`:** Elapsed time taken.

---

## 3. Recursively Copying a Folder (`scp -r`)

Passing a directory straight to `scp` fails because it expects a single file by default. To copy an entire folder and everything inside it, add the **`-r`** (recursive) flag:

```bash
scp -r project-folder/ lab-server:/home/abdullah/
```

This works well for a one-time transfer of a small folder. The limitation shows up if you run that same command again later: **`scp -r` is a blind copy**. It walks the entire directory and re-transfers every single file from scratch, even if only one line in one file changed.

---

## 4. Synchronization with `rsync`

That limitation is where **`rsync`** comes in. `rsync` is a separate Linux utility built specifically for **synchronizing** files and directories between two locations (locally or over SSH).

Instead of blindly copying everything over again like `scp -r`, `rsync` uses **delta transfer**:
* It compares the source and destination first.
* It transfers **only the files (or parts of files) that actually changed** since the last run.

In spirit, that is closer to how Git updates changes—except without commit history. For quick, occasional transfers of a file or small folder, `scp` is simple and already built into OpenSSH. When you need to keep large directories in sync repeatedly without re-sending unchanged data, `rsync` is usually the better tool.

---

In the next lesson, we move from SSH file transfers to **`curl`**—the command-line tool for making HTTP and REST API requests directly from the terminal.