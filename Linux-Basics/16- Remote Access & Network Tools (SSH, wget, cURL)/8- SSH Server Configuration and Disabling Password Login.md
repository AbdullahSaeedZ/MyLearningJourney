# SSH Server Configuration and Disabling Password Login (`/etc/ssh/sshd_config`)

In Lesson 5, we configured the **Client** file (`~/.ssh/config`) to create aliases and connection shortcuts for outgoing connections. In Lesson 7, we generated an SSH key pair and deployed the public key to the Server so `abdullah` can log in without a password.

Even with key-based login working, password authentication is still enabled as a fallback. To change how the **Server** handles incoming connections—such as disabling password login altogether or changing the default port—you edit the **Server** configuration file: **`/etc/ssh/sshd_config`**.

---

## Our Scenario

* **Client (You):** `abdullah` sitting at a Fedora workstation.
* **Server (Remote Machine):** A headless Linux server located at `203.0.113.45` (configured as `lab-server` in `~/.ssh/config`).

| File | Location | Purpose |
| :--- | :--- | :--- |
| `~/.ssh/config` | **Client** | Aliases, default usernames, and ports for outgoing connections |
| `/etc/ssh/sshd_config` | **Server** | System-wide rules for how `sshd` accepts incoming connections |

---

## 1. Opening and Reading `/etc/ssh/sshd_config`

Editing the Server configuration requires administrator privileges:

```bash
sudo nano /etc/ssh/sshd_config
```

*(On some distributions like Fedora, extra drop-in overrides can also exist inside `/etc/ssh/sshd_config.d/`, and those files can override settings in the main config if they specify the same directive.)*

Inside the file, most lines start with `#` (commented out), for example:

```text
#Port 22
#PermitRootLogin prohibit-password
#PasswordAuthentication yes
```

* **What commented lines mean:** They do **not** mean the feature is disabled. They display the **built-in default value** that `sshd` uses automatically.
* **How to change a setting:** Remove the `#` at the start of the line (uncomment it) and change the value.

---

## 2. Disabling Password Authentication System-Wide

> **Important safety check:** Only disable password login *after* verifying that SSH key login works (Lesson 7). Otherwise, you can lock yourself out of the server.

Find the `PasswordAuthentication` line, uncomment it, and change `yes` to `no`:

```text
PasswordAuthentication no
```

Save and close the file.

* **System-wide effect:** This directive applies to **every user account** on the Server. No user will be able to log in with a password over SSH—only valid SSH keys in `~/.ssh/authorized_keys` will be accepted.

---

## 3. Validating and Applying the Change

Before restarting the SSH daemon, validate the syntax so a typo does not break `sshd`:

```bash
sudo sshd -t
```

If it prints nothing, the configuration syntax is valid. Next, reload or restart `sshd` so the new rule takes effect:

```bash
sudo systemctl restart sshd
```

*(Good habit on remote servers: keep your current SSH terminal open while opening a **second** terminal window to test `ssh lab-server`. If anything went wrong, you still have the first session open to fix it.)*

---

## 4. Other Common Things You Can Configure in `sshd_config`

Beyond disabling passwords, `/etc/ssh/sshd_config` gives administrators fine-grained control over SSH access:

* **Changing the listening port (`Port`):** Move SSH off port `22` to a custom port (note: on Fedora, you also need to update `firewalld` and SELinux rules for the new port).
* **Controlling root login (`PermitRootLogin`):** Block direct SSH logins as the `root` user (`no`) so everyone must log in as a regular user and use `sudo`.
* **Restricting allowed users or groups (`AllowUsers` / `AllowGroups`):** Limit SSH access strictly to specific accounts or Linux groups.
* **Per-user or per-group exceptions (`Match` blocks):** Apply rules selectively—for example, disabling passwords system-wide while allowing password authentication only for one specific user or internal subnet.
* **Idle session timeouts (`ClientAliveInterval`):** Automatically disconnect idle SSH sessions after a set period.
* **Limiting login attempts (`MaxAuthTries`):** Cap how many failed authentication attempts are allowed per connection.