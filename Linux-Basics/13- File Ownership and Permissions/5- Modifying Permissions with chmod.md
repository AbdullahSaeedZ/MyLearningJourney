# Modifying Permissions with chmod

Now ask yourself: you just wrote a new deployment script (`deploy.sh`), or you created a configuration file holding database passwords, and by default Linux gave it `-rw-r--r--` (`644`)—meaning you cannot run your script yet, and every other user on the machine can read your secrets. How do you flip individual permission bits on or off, or overwrite the entire 9-bit mask at once?

Linux provides the **`chmod`** (**ch**ange **mod**e) command, which modifies file permissions using either **Symbolic Mode** (targeted adjustments) or **Numeric/Octal Mode** (setting the full bitmask directly).

---

## 1. Who Can Run `chmod`?

Only two accounts are allowed to modify the permissions of a file or directory:
1. The **User Owner** of the file.
2. The **`root`** user (via `sudo`).

Even if a group member has full `rwx` permissions on a file, they still cannot run `chmod` on it unless they own it or use `sudo`.

---

## 2. Method A: Symbolic Mode (Targeted Changes)

Symbolic mode lets you add, remove, or set specific permissions for specific scopes without having to recalculate the other bits.

### Syntax Structure:
```text
 chmod   [who][operator][permissions]   <target_file>
          ───  ────────  ───────────
           │      │           │
           │      │           └──► r (read), w (write), x (execute)
           │      └──────────────► + (add), - (remove), = (set exact)
           └─────────────────────► u (user), g (group), o (others), a (all)
```

```text
┌─────────┬───────────────────────────────────────────────────────┐
│ Symbol  │ Meaning                                               │
├─────────┼───────────────────────────────────────────────────────┤
│ u       │ User (the file's owner)                               │
│ g       │ Group (the file's owning group)                       │
│ o       │ Others (everyone else)                                │
│ a       │ All (shortcut for u, g, and o combined)               │
├─────────┼───────────────────────────────────────────────────────┤
│ +       │ Adds the specified permission(s) without touching     │
│         │ existing ones.                                        │
│ -       │ Removes the specified permission(s) without touching  │
│         │ existing ones.                                        │
│ =       │ Overwrites the scope's permissions with the exact     │
│         │ letters given (clears any unlisted bits).             │
└─────────┴───────────────────────────────────────────────────────┘
```

### Practical Scenarios:

#### Scenario 1: Making a Script Executable for Yourself (`u+x`)
Newly created scripts default to `-rw-r--r--`. Add execute (`x`) permission for the User Owner (`u`):

```bash
abdullah@fedora:~$ chmod u+x deploy.sh
abdullah@fedora:~$ ls -l deploy.sh
-rwxr--r--. 1 abdullah developers 420 Dec  8 13:10 deploy.sh
```

#### Scenario 2: Revoking Access from Group and Others (`go-r`)
Lock down a sensitive `secrets.env` file so neither your group (`g`) nor others (`o`) can read it:

```bash
abdullah@fedora:~$ chmod go-r secrets.env
abdullah@fedora:~$ ls -l secrets.env
-rw-------. 1 abdullah developers 128 Dec  8 13:12 secrets.env
```

#### Scenario 3: Adding Read Permission for Everyone (`a+r`)
Make a documentation file readable by User, Group, and Others at once:

```bash
abdullah@fedora:~$ chmod a+r README.md
```

#### Scenario 4: Setting Exact Permissions with `=` (`u=rwx,g=rx,o=`)
Use commas (with no spaces) to assign exact permission sets across multiple scopes in one command. Leaving the right side of `o=` blank strips all permissions from `others`:

```bash
abdullah@fedora:~$ chmod u=rwx,g=rx,o= deploy.sh
abdullah@fedora:~$ ls -l deploy.sh
-rwxr-x---. 1 abdullah developers 420 Dec  8 13:15 deploy.sh
```

---

## 3. Method B: Numeric (Octal) Mode (Full Bitmask)

When you want to set all three scopes (`u`, `g`, `o`) cleanly in one step, pass the **3-digit octal bitmask** (`r=4`, `w=2`, `x=1`) directly to `chmod`.

### Syntax:
```bash
chmod <octal_mode> <target_file>
```

### Practical Scenarios:

#### Scenario 1: Standard Executable Script or Directory (`755`)
Give the owner full control (`7 = rwx`), and allow group and others to read and execute (`5 = r-x`):

```bash
abdullah@fedora:~$ chmod 755 deploy.sh
abdullah@fedora:~$ ls -l deploy.sh
-rwxr-xr-x. 1 abdullah developers 420 Dec  8 13:18 deploy.sh
```

#### Scenario 2: Standard File (`644`)
Give the owner read/write (`6 = rw-`), and give group and others read-only access (`4 = r--`):

```bash
abdullah@fedora:~$ chmod 644 config.json
abdullah@fedora:~$ ls -l config.json
-rw-r--r--. 1 abdullah developers 512 Dec  8 13:19 config.json
```

#### Scenario 3: Private File (`600`)
Give only the owner read/write (`6 = rw-`), and strip all access from group and others (`0 = ---`):

```bash
abdullah@fedora:~$ chmod 600 id_rsa
abdullah@fedora:~$ ls -l id_rsa
-rw-------. 1 abdullah developers 1679 Dec  8 13:20 id_rsa
```

---

## 4. Modifying Permissions Recursively (`-R`)

Just like `chown`, running `chmod` on a directory modifies **only** the directory container itself. To apply a permission change across a directory and every file/subdirectory inside it, pass **`-R`**:

```bash
abdullah@fedora:~$ chmod -R 750 /var/www/backend_api/
```

> **Caution with `chmod -R`:** Be careful running `chmod -R 755` or `chmod -R 644` blindly on mixed folders—`755` will make every plain text file executable, while `644` will strip the `x` bit from subdirectories (blocking anyone from entering them with `cd`).

---

## 5. Symbolic vs. Numeric: Which Should You Use?

```text
┌───────────────────────────┬──────────────────────────────────────────────────────────┐
│ Approach                  │ Best Used When                                           │
├───────────────────────────┼──────────────────────────────────────────────────────────┤
│ Symbolic (u+x, go-w)      │ You want to toggle one specific bit without caring what  │
│                           │ the remaining bits currently are.                        │
├───────────────────────────┼──────────────────────────────────────────────────────────┤
│ Numeric (755, 644, 600)   │ You want to enforce an exact, known permission baseline  │
│                           │ across User, Group, and Others simultaneously.           │
└───────────────────────────┴──────────────────────────────────────────────────────────┘
```

---

## Key Takeaways

* **Ownership Gate:** Only the file's **User Owner** or **`root`** (`sudo`) can run `chmod`.
* **Symbolic Mode:** Combines scope (`u`, `g`, `o`, `a`), operator (`+`, `-`, `=`), and flags (`r`, `w`, `x`) for surgical edits (e.g., `chmod u+x script.sh`).
* **Numeric Mode:** Overwrites all 9 bits at once using a 3-digit octal bitmask (e.g., `chmod 755`, `chmod 644`, `chmod 600`).
* **Recursive Flag (`-R`):** Applies permission changes throughout an entire directory hierarchy.