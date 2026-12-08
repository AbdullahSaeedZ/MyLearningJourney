# Users, Groups, and File Ownership

Now ask yourself: Linux is built from the ground up as a multi-user operating system where dozens of human users and background system services (like web servers and database engines) share the same machine simultaneously. How does the kernel prevent one user—or a compromised background service—from reading, modifying, or deleting another user's private files?

It solves this by stamping every single file and directory on the filesystem with two ownership tags: a **User Owner** and a **Group Owner**.

---

## 1. User Owner vs. Group Owner

When you create a file in Linux, the filesystem records two numeric identifiers inside the file's metadata (inode):

### A. User Owner (UID)
* **What it is:** The single user account that owns the file (by default, the user who created it).
* **Purpose:** Grants individual control over personal files, configuration scripts, and home directory data.

### B. Group Owner (GID)
* **What it is:** A named collection of user accounts grouped together under a single Group ID.
* **Purpose:** Solves collaboration at scale. Instead of configuring access rules for 20 backend developers one by one, you place all 20 users into a `developers` group and assign that group as the group owner of the shared project directory.

```text
 ┌────────────────────────────────────────────────────────┐
 │                 File: deploy_api.sh                    │
 ├───────────────────────────┬────────────────────────────┤
 │ User Owner: abdullah      │ Group Owner: developers    │
 │ (Single individual)       │ (Shared team of users)     │
 └───────────────────────────┴────────────────────────────┘
```

### Primary Group vs. Secondary Groups
Every Linux user belongs to:
1. **One Primary Group:** By default on Fedora and most modern distributions, creating a user named `abdullah` automatically creates a matching private primary group also named `abdullah`. Every new file you create is stamped with your primary group.
2. **Zero or More Secondary (Supplementary) Groups:** Additional groups you are added to for shared access (such as `wheel` for `sudo` privileges, or `developers` for shared project folders).

---

## 2. Inspecting Ownership with `ls -l`

You can view the user and group ownership of any file or directory using **`ls -l`** (long listing format):

```bash
abdullah@fedora:~$ touch report.txt
abdullah@fedora:~$ ls -l report.txt
-rw-r--r--. 1 abdullah abdullah 0 Dec  8 11:30 report.txt
```

### Column Breakdown:
```text
 -rw-r--r--.   1    abdullah     abdullah     0   Dec  8 11:30   report.txt
 ───────────   ─    ────────     ────────     ─   ────────────   ──────────
 Permissions Links  User Owner  Group Owner  Size  Timestamp      Filename
```

* **3rd Column (`abdullah`):** The **User Owner** who owns `report.txt`.
* **4th Column (`abdullah`):** The **Group Owner** assigned to `report.txt`.

---

## 3. How Changing a User's Primary Group Affects Files

When an administrator changes a user's **primary group**, Linux enforces an important rule:
* **Existing files do NOT change automatically.** Files created earlier keep the group stamp they had when they were born.
* **Newly created files inherit the new primary group.** Any file or directory the user creates from that point forward is automatically stamped with the new primary group.

### Demonstration:
Suppose an administrator creates a `developers` group and switches `abdullah`'s primary group to `developers` using `usermod -g`:

```bash
# 1. Create a new group called 'developers'
abdullah@fedora:~$ sudo groupadd developers

# 2. Change abdullah's primary group (-g) to 'developers'
abdullah@fedora:~$ sudo usermod -g developers abdullah
```

*(Note: Group membership changes take effect on the user's next login session, or immediately in the current shell using `newgrp developers`.)*

Now create a second file (`app.cs`) and compare it against the older `report.txt` using `ls -l`:

```bash
abdullah@fedora:~$ touch app.cs
abdullah@fedora:~$ ls -l
-rw-r--r--. 1 abdullah abdullah   0 Dec  8 11:30 report.txt
-rw-r--r--. 1 abdullah developers 0 Dec  8 11:35 app.cs
```

```text
 Before Primary Group Change:
 [ report.txt ] ──> User: abdullah | Group: abdullah   (Remains unchanged)

 After Primary Group Change (usermod -g developers abdullah):
 [ app.cs ]     ──> User: abdullah | Group: developers (Inherits new primary group)
```

---

## Key Takeaways

* **Dual Ownership:** Every file and directory in Linux has both a **User Owner** (individual) and a **Group Owner** (collection of users).
* **Reading `ls -l`:** Column 3 shows the **User Owner**, and Column 4 shows the **Group Owner**.
* **Primary Group Inheritance:** Newly created files automatically receive the creator's **primary group** as their group owner.
* **Existing Files Stay Static:** Changing a user's primary group (`usermod -g`) affects future files only; existing files retain their original group ownership until explicitly modified.