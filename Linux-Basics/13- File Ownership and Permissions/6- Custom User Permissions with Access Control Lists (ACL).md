# Custom User Permissions with Access Control Lists (ACL)

Now ask yourself: standard Linux permissions only give you three buckets—**one** User Owner (`u`), **one** Group Owner (`g`), and **everyone else** (`o`). What happens if `abdullah` owns `api_keys.json` (with group `developers`), and you need to give **one specific user** (`sami`, who is not in `developers`) read access—without changing the file's owner, without asking an admin to create a brand-new group, and without opening `others` (`o`) so every user on the server can read it?

Linux solves this limitation with **Access Control Lists (ACLs)**, allowing you to attach extra, per-user or per-group permission rules directly to any file or directory.

---

## 1. The Limitation of Standard `u/g/o` Permissions

Standard POSIX permissions (`rwxr-x---`) are rigid because every file supports at most **one** owning user and **one** owning group:

```text
 File: api_keys.json  (-rw-r-----  abdullah : developers)
 ├── User Owner (abdullah) ──> rw-
 ├── Group Owner (developers) ──> r--
 └── Others (everyone else, including sami) ──> ---  <-- Blocked!
```

If you run `chmod o+r api_keys.json` to let `sami` read the file, you accidentally expose `api_keys.json` to **every single user and service account** on the system.

**ACLs** extend the file's inode metadata so you can carve out exceptions for specific named users (`user:sami:r--`) or specific extra groups (`group:auditors:r--`) while keeping `others` locked at `---`.

---

## 2. Inspecting ACLs (`getfacl`)

Before modifying ACLs, inspect a file's existing Access Control List using **`getfacl`** (**get** **f**ile **ACL**):

```bash
abdullah@fedora:~$ getfacl api_keys.json
# file: api_keys.json
# owner: abdullah
# group: developers
user::rw-
group::r--
other::---
```

Notice how the three standard entries (`user::`, `group::`, `other::` with empty middle fields) represent the default owner, owning group, and others you already see in `ls -l`.

---

## 3. Adding and Modifying ACL Rules (`setfacl -m`)

Use **`setfacl`** (**set** **f**ile **ACL**) with the **`-m`** (modify) flag to grant custom permissions to a specific user or group.

### Syntax:
```bash
# Grant permissions to a specific user:
setfacl -m u:<username>:<perms> <target_file>

# Grant permissions to a specific group:
setfacl -m g:<groupname>:<perms> <target_file>
```

### Demonstration: Granting `sami` Read Access (`u:sami:r`)
```bash
abdullah@fedora:~$ setfacl -m u:sami:r api_keys.json
```

Now inspect the file again with `getfacl`:

```bash
abdullah@fedora:~$ getfacl api_keys.json
# file: api_keys.json
# owner: abdullah
# group: developers
user::rw-
user:sami:r--          <-- Custom rule added for sami only
group::r--
mask::r--
other::---             <-- Everyone else remains locked out
```

```text
 File: api_keys.json
 ├── user::rw-        (abdullah: read & write)
 ├── user:sami:r--    (sami: read-only exception)
 ├── group::r--       (developers: read-only)
 └── other::---       (all other users: denied)
```

---

## 4. Spotting ACLs in `ls -l` (The `+` Indicator)

Whenever a file or directory has active extended ACL rules attached to it, `ls -l` displays a **`+`** sign right at the end of the 10-character file mode:

```bash
abdullah@fedora:~$ ls -l api_keys.json
-rw-r-----+ 1 abdullah developers 128 Dec  8 14:05 api_keys.json
          ▲
          └── '+' indicates extended ACL rules are active on this file
```

*(Note: When an ACL is active, the middle group triplet shown by `ls -l` reflects the ACL **mask**—the maximum effective permissions allowed for named users and groups—rather than just the primary group.)*

---

## 5. Removing ACL Rules (`setfacl -x` and `setfacl -b`)

When you no longer need a custom exception, you can remove either a single user's entry or wipe all extended ACL rules at once:

### Remove a Specific User's Rule (`-x`):
```bash
abdullah@fedora:~$ setfacl -x u:sami api_keys.json
```

### Remove All Extended ACL Rules (`-b` — Base):
Strips every custom ACL entry and returns the file to standard `u/g/o` permissions (removing the `+` sign in `ls -l`):

```bash
abdullah@fedora:~$ setfacl -b api_keys.json
abdullah@fedora:~$ ls -l api_keys.json
-rw-r-----. 1 abdullah developers 128 Dec  8 14:05 api_keys.json
```

---

## 6. Quick Reference Table

```text
┌──────────────────────────────────────────┬─────────────────────────────────────────────────┐
│ Command                                  │ Purpose                                         │
├──────────────────────────────────────────┼─────────────────────────────────────────────────┤
│ getfacl <file>                           │ Displays all standard and custom ACL entries.   │
│ setfacl -m u:<user>:<rwx> <file>         │ Grants/modifies permissions for a named user.   │
│ setfacl -m g:<group>:<rwx> <file>        │ Grants/modifies permissions for a named group.  │
│ setfacl -x u:<user> <file>               │ Removes the custom rule for a specific user.    │
│ setfacl -b <file>                        │ Removes all extended ACL entries from the file. │
└──────────────────────────────────────────┴─────────────────────────────────────────────────┘
```

---

## Key Takeaways

* **Why ACLs Exist:** Standard permissions only allow one User Owner and one Group Owner; ACLs let you grant access to specific named users or extra groups without exposing files to `others` (`o`).
* **Inspecting (`getfacl`):** Shows the file's complete permission list, including custom `user:<name>:<perms>` rules.
* **Modifying & Removing (`setfacl`):** Use `-m` to add/update rules, `-x` to delete a specific entry, and `-b` to strip all custom ACLs.
* **The `+` Sign in `ls -l`:** A trailing `+` on the file mode (e.g., `-rw-r-----+`) tells you immediately that extended ACL rules are attached to that file.