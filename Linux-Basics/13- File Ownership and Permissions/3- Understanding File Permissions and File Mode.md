# Understanding File Permissions and File Mode

Now ask yourself: stamping a file with a **User Owner** (`abdullah`) and a **Group Owner** (`developers`) tells the kernel *who* the file belongs to—but how does the operating system know *what* those users are actually allowed to do with it? Can `developers` edit the file, or only read it? And what about every other user on the machine?

Linux controls access through a permission system built on **three actions** (`r`, `w`, `x`) evaluated across **three user scopes** (`u`, `g`, `o`), encoded directly into a 10-character string called the **File Mode**.

---

## 1. The Three Permission Types (`r`, `w`, `x`)

Every file and directory on a Linux filesystem evaluates the exact same three permission types: **Read (`r`)**, **Write (`w`)**, and **Execute (`x`)**. However, because a regular file stores raw data while a directory stores a list of filenames and inodes, each permission behaves differently depending on whether it is applied to a file or a directory:

```text
┌───────────────────┬─────────────────────────────────────────┬─────────────────────────────────────────┐
│ Permission        │ Effect on a Regular File                │ Effect on a Directory                   │
├───────────────────┼─────────────────────────────────────────┼─────────────────────────────────────────┤
│ Read (r)          │ Open and view the file's contents       │ List the names of files inside the      │
│                   │ (e.g., cat, less, grep).                │ directory (e.g., ls).                   │
├───────────────────┼─────────────────────────────────────────┼─────────────────────────────────────────┤
│ Write (w)         │ Modify, overwrite, or truncate the      │ Create, rename, or delete files inside  │
│                   │ file's contents (does NOT control       │ the directory (even if you don't own    │
│                   │ deleting the file itself).              │ the file being deleted).                │
├───────────────────┼─────────────────────────────────────────┼─────────────────────────────────────────┤
│ Execute (x)       │ Run the file as an executable program   │ Enter/traverse the directory (cd into   │
│                   │ or shell script.                        │ it) and access file metadata/inodes.    │
└───────────────────┴─────────────────────────────────────────┴─────────────────────────────────────────┘
```

> **Important Directory Nuance:**  
> To enter a directory with `cd` and read files inside it, you need **Execute (`x`)** permission on the directory. Having `r` without `x` on a folder lets you list filenames (`ls`), but blocks you from entering the folder or reading any file contents inside it.

---

## 2. The Three Permission Scopes (`u`, `g`, `o`)

When a process attempts to open, edit, or execute a file, the kernel checks who is making the request and categorizes them into exactly **one** of three scopes (evaluated in order from top to bottom):

1. **User (`u` — Owner):**  
   Applies if the requesting user's UID matches the file's **User Owner**.
2. **Group (`g` — Owning Group):**  
   Applies if the user is *not* the User Owner, but belongs to the file's **Group Owner**.
3. **Others (`o` — Everyone Else):**  
   Applies if the user is neither the User Owner nor a member of the Group Owner.

```text
                    ┌────────────────────────────┐
                    │  Process Requests Access   │
                    └─────────────┬──────────────┘
                                  │
                                  ▼
                 ┌─────────────────────────────────┐
                 │ Is User == File's User Owner?   │──( Yes )──> Apply User (u) permissions
                 └────────────────┬────────────────┘
                                  │ (No)
                                  ▼
                 ┌─────────────────────────────────┐
                 │ Is User in File's Group Owner?  │──( Yes )──> Apply Group (g) permissions
                 └────────────────┬────────────────┘
                                  │ (No)
                                  ▼
                 Apply Others (o) permissions
```

---

## 3. Reading the File Mode (`ls -l`)

When you run `ls -l`, the very first 10-character column is called the **File Mode**. It displays the file type followed by the three permission triplets (`u`, `g`, `o`).

```bash
abdullah@fedora:~$ ls -l deploy_api.sh
-rwxr-xr-- 1 abdullah developers 420 Dec  8 12:00 deploy_api.sh
```

### Anatomy of `-rwxr-xr--`:
```text
  -     rwx     r-x     r--
  │     ───     ───     ───
  │      │       │       │
  │      │       │       └──► 3. Others (o): Read only (no write, no execute)
  │      │       └──────────► 2. Group (g):  Read + Execute (no write)
  │      └──────────────────► 1. User (u):   Read + Write + Execute
  └─────────────────────────► File Type:     '-' = Regular file ('d' = Directory, 'l' = Symlink)
```

### How Dashes (`-`) Work:
* Each scope always reserves **three fixed slots** in exact order: **`r`**, then **`w`**, then **`x`**.
* If a permission is **granted**, its letter (`r`, `w`, or `x`) appears in that slot.
* If a permission is **denied**, a dash (**`-`**) holds that slot's place so the positions never shift.
    * Example: `r-x` means Read is **on**, Write is **off** (`-`), and Execute is **on**.
    * Example: `---` means all three permissions are **off** (zero access).

---

## Key Takeaways

* **Same Three Flags, Different Contexts:** `r`, `w`, and `x` govern reading/writing/executing on regular files, whereas on directories they govern listing (`r`), creating/deleting entries (`w`), and entering/traversing (`x`).
* **Three Scopes (`u`, `g`, `o`):** Every access check resolves to **User** (owner), **Group** (owning group), or **Others** (everyone else).
* **File Mode Layout:** The 10-character string in `ls -l` starts with the file type (`-` or `d`), followed by three 3-character `rwx` triplets for User, Group, and Others.
* **Positional Dashes (`-`):** A dash indicates a disabled permission bit in that exact `r`, `w`, or `x` position.