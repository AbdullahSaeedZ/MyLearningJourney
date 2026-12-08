# Permission Bitmasks and Numeric Representation

Now ask yourself: you know how to read permissions as 9-character strings like `rwxr-xr-x`, where each position is either turned on or turned off—but storing and comparing 9-character text strings for every file on disk would be slow and wasteful. How can the Linux kernel compress all nine on/off switches into a compact, numeric format?
The Linux kernel stores file permissions as a **3-digit octal (base-8) bitmask**, where each permission (`r`, `w`, `x`) corresponds to a single binary bit position.

---

## 1. The Core Idea: Permissions as a 3-Bit Bitmask

For any single scope (`User`, `Group`, or `Others`), there are three binary switches (`r`, `w`, `x`). Each switch is assigned a power-of-2 bit weight:

* **Read (`r`)** = $2^2$ = **`4`** (`100` in binary)
* **Write (`w`)** = $2^1$ = **`2`** (`010` in binary)
* **Execute (`x`)** = $2^0$ = **`1`** (`001` in binary)
* **None (`-`)** = **`0`** (`000` in binary)

```text
 Bit Position:    [ Bit 2 ]       [ Bit 1 ]       [ Bit 0 ]
 Permission:       Read (r)        Write (w)      Execute (x)
 Binary Value:       100             010             001
 Decimal/Octal:       4               2               1
```

Because each permission occupies its own isolated bit position, adding their decimal values together is identical to performing a **bitwise `OR` (`|`)**:
* `r` + `w` + `x` $\rightarrow$ `4 | 2 | 1` = `4 + 2 + 1` = **`7`** (`111` in binary)
* `r` + `x`     $\rightarrow$ `4 | 1` = `4 + 0 + 1` = **`5`** (`101` in binary)
* `r` + `w`     $\rightarrow$ `4 | 2` = `4 + 2 + 0` = **`6`** (`110` in binary)

---

## 2. How This Connects to Bitmasks in Programming (C# Example)

In backend programming, whenever you need to pack multiple boolean flags into a single integer, you define a `[Flags]` enum using powers of two (`1`, `2`, `4`, `8`...) and combine or check them using bitwise operators (`|`, `&`).

The Linux kernel's `st_mode` field inside every file's inode uses the exact same pattern:

```csharp
[Flags]
enum FilePermissions
{
    None    = 0, // 000
    Execute = 1, // 001 (2^0)
    Write   = 2, // 010 (2^1)
    Read    = 4  // 100 (2^2)
}

// Combining permissions with bitwise OR (equivalent to chmod 6 / rw-)
FilePermissions userPerms = FilePermissions.Read | FilePermissions.Write; // 4 | 2 = 6 (110)

// Kernel checking if Write permission is enabled using bitwise AND
bool canWrite = (userPerms & FilePermissions.Write) != 0; // true
```

In both C# and the Linux kernel, a single integer holds every flag cleanly, and checking access takes one CPU instruction (`AND`).

---

## 3. Complete 3-Bit Lookup Table (`0` through `7`)

Because 3 binary bits (`000` to `111`) can represent exactly **8 combinations** (`0` through `7`), every possible `rwx` triplet maps to a single octal digit:

```text
┌─────────┬────────┬───────────┬──────────────────────────┐
│ Number  │ Binary │ Symbolic  │ Meaning                  │
├─────────┼────────┼───────────┼──────────────────────────┤
│ 0       │ 000    │ ---       │ No permissions           │
│ 1       │ 001    │ --x       │ Execute only             │
│ 2       │ 010    │ -w-       │ Write only               │
│ 3       │ 011    │ -wx       │ Write + Execute (2 + 1)  │
│ 4       │ 100    │ r--       │ Read only                │
│ 5       │ 101    │ r-x       │ Read + Execute (4 + 1)   │
│ 6       │ 110    │ rw-       │ Read + Write (4 + 2)     │
│ 7       │ 111    │ rwx       │ Read + Write + Execute   │
└─────────┴────────┴───────────┴──────────────────────────┘
```

---

## 4. Combining the Three Scopes into a 3-Digit Mode

A complete permission mode combines **three independent 3-bit masks** (9 bits total) side by side in exact order: **User (`u`)**, **Group (`g`)**, and **Others (`o`)**.

### Example A: `755` (`-rwxr-xr-x`) — Standard for Executable Scripts & Directories
```text
 Scope:       User (u)         Group (g)        Others (o)
 Symbolic:      rwx              r-x              r-x
 Binary:        111              101              101
 Calculation:  4+2+1            4+0+1            4+0+1
 Octal Digit:    7                5                5
```
* **User (`7`):** Full read, write, and execute control.
* **Group (`5`):** Can read and execute, but cannot modify.
* **Others (`5`):** Can read and execute, but cannot modify.

### Example B: `644` (`-rw-r--r--`) — Standard for Regular Data & Source Files
```text
 Scope:       User (u)         Group (g)        Others (o)
 Symbolic:      rw-              r--              r--
 Binary:        110              100              100
 Calculation:  4+2+0            4+0+0            4+0+0
 Octal Digit:    6                4                4
```
* **User (`6`):** Can read and edit the file.
* **Group (`4`):** Read-only access.
* **Others (`4`):** Read-only access.

### Example C: `600` (`-rw-------`) — Private Secrets & SSH Keys
```text
 Scope:       User (u)         Group (g)        Others (o)
 Symbolic:      rw-              ---              ---
 Binary:        110              000              000
 Octal Digit:    6                0                0
```
* **User (`6`):** Full read and write access.
* **Group (`0`) & Others (`0`):** Completely locked out (`000`).

---

## Key Takeaways

* **Bitwise Weights:** `r = 4` (`100`), `w = 2` (`010`), and `x = 1` (`001`).
* **Bitwise `OR` Combination:** Adding the weights of active permissions (`4 + 2 + 1 = 7`) builds an octal digit representing that scope's 3-bit mask.
* **Three-Digit Layout:** Every numeric mode reads left-to-right as **[User][Group][Others]** (e.g., `755`, `644`, `600`).
* **System Defaults:** Standard data files typically default to `644` (`rw-r--r--`), while executable scripts and directories typically use `755` (`rwxr-xr-x`).