# Project: `/etc/passwd` ETL Pipeline — Overview & Milestones

## 1. Project Goal

Build a real-world Bash automation script that sets up its own environment and runs an **ETL** operation on Linux user records stored in `/etc/passwd`, loading the processed data into a MySQL database.

The goal is not data engineering—this project is a practical vehicle for learning **Bash automation**: pre-flight checks, dependency management, service verification, and repeatable execution.

## 2. What Is ETL?

**ETL** stands for **Extract, Transform, Load**:

1. **Extract:** Read raw data from a source (here, `/etc/passwd`).
2. **Transform:** Clean, filter, or reshape the data to match the target format (e.g., splitting colon-separated fields and picking relevant columns).
3. **Load:** Insert the prepared data into the destination (here, a MySQL database table).

---

## 3. High-Level Milestones (Draft)

```text
[1. Distro Detection]  (side mission: /etc/os-release -> pick apt/dnf/etc.)
          │
          ▼
[2. Check Docker]  ──(missing)──►  [Check curl -> Install Docker]
          │
          ▼
[3. Check Docker Service]  ──(stopped)──►  [Start / Enable Docker]
          │
          ▼
[4. Check MySQL]  ──(missing/stopped)──►  [Ensure MySQL Container/Service Is Running]
          │
          ▼
[5. Run ETL Pipeline]
    ├── Extract   (/etc/passwd)
    ├── Transform (clean / format rows)
    └── Load      (insert into MySQL)
          │
          ▼
[6. Cleanup & Verify]
```
