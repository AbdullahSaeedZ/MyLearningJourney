# Compressing and Decompressing with gzip

Now ask yourself: you just bundled your project into `backend_app.tar`, so everything is packed into one neat file—but it still takes up the exact same disk space and bandwidth as the raw files inside it. How do you shrink that `.tar` archive (or a massive log file) down to a fraction of its size before transferring it, and how do you restore it back to its original byte-for-byte state?

In Linux, the standard utility for single-file compression is **`gzip`** (GNU Zip).

---

## 1. How `gzip` Works Under the Hood

`gzip` uses the **DEFLATE** compression algorithm (a combination of LZ77 dictionary coding and Huffman coding) to scan a stream of bytes, replace repeated data sequences with compact pointers, and write out a compressed binary file ending in **`.gz`**.

```text
 ┌───────────────────────────┐       gzip        ┌──────────────────────────────┐
 │    backend_app.tar        │ ────────────────> │    backend_app.tar.gz        │
 │    (10 MB raw bundle)     │   (In-place)      │    (2.4 MB compressed file)  │
 └───────────────────────────┘                   └──────────────────────────────┘
  (Deleted automatically)                         (Replaces original on disk)
```

### Two Critical Behaviors of `gzip`:
1. **In-Place Replacement (Destructive by Default):**  
   Unlike `tar` (which keeps your source files intact), `gzip` compresses your target file into `<filename>.gz` and **deletes the original uncompressed file** automatically once compression succeeds.
2. **Single-File Operation Only:**  
   `gzip` cannot bundle multiple files or directory trees together. If you point it at a directory, it fails unless forced with `-r`—and even with `-r`, it compresses every file *individually* inside the folders rather than creating one combined package. That is why we always archive with `tar` first.

---

## 2. Compressing Files (`gzip`)

Suppose you have a raw `.tar` archive or a large text log file (`server.log`):

```bash
abdullah@fedora:~$ ls -lh backend_app.tar
-rw-r--r--. 1 abdullah abdullah 10M Dec  7 09:45 backend_app.tar

abdullah@fedora:~$ gzip backend_app.tar

abdullah@fedora:~$ ls -lh backend_app.tar*
-rw-r--r--. 1 abdullah abdullah 2.4M Dec  7 09:45 backend_app.tar.gz
```

Notice what happened:
* `backend_app.tar` vanished.
* `backend_app.tar.gz` took its place at roughly **24% of the original size**.

### Keeping the Original File (`-k`)
If you want to compress a file while preserving the original uncompressed copy on disk, pass the **`-k`** (`--keep`) flag:

```bash
abdullah@fedora:~$ gzip -k server.log
abdullah@fedora:~$ ls -lh server.log*
-rw-r--r--. 1 abdullah abdullah  50M Dec  7 09:46 server.log
-rw-r--r--. 1 abdullah abdullah 6.1M Dec  7 09:46 server.log.gz
```

---

## 3. Decompressing Files (`gunzip` / `gzip -d`)

To restore a `.gz` file back to its original uncompressed form, you can use either **`gzip -d`** (decompress) or its dedicated alias command, **`gunzip`**:

```bash
abdullah@fedora:~$ gunzip backend_app.tar.gz
# Equivalent command:
# abdullah@fedora:~$ gzip -d backend_app.tar.gz

abdullah@fedora:~$ ls -lh backend_app.tar*
-rw-r--r--. 1 abdullah abdullah 10M Dec  7 09:45 backend_app.tar
```

```text
 ┌──────────────────────────────┐     gunzip      ┌───────────────────────────┐
 │    backend_app.tar.gz        │ ──────────────> │    backend_app.tar        │
 │    (2.4 MB compressed file)  │   (In-place)    │    (10 MB raw bundle)     │
 └──────────────────────────────┘                 └───────────────────────────┘
  (Deleted automatically)                          (Restored to original)
```

Just like compression, decompression happens **in-place**: `backend_app.tar.gz` is removed, and the original `10M` `backend_app.tar` file is restored.

---

## 4. Inspecting Compression Ratios (`gzip -l`)

Before decompressing a large `.gz` file, you can check its compressed size, uncompressed size, and savings percentage using the **`-l`** (list) flag:

```bash
abdullah@fedora:~$ gzip -l backend_app.tar.gz
         compressed        uncompressed  ratio uncompressed_name
            2516582            10485760  76.0% backend_app.tar
```

---

## 5. The Two-Step Friction Problem

Look at the workflow we currently have to follow to pack and unpack a project directory:

```text
Packing:    [ backend_app/ ] ──(1. tar -cvf)──> [ backend_app.tar ] ──(2. gzip)──> [ backend_app.tar.gz ]
Unpacking:  [ backend_app.tar.gz ] ──(1. gunzip)──> [ backend_app.tar ] ──(2. tar -xvf)──> [ backend_app/ ]
```

Running two separate commands every time you want to bundle or extract software—and generating an intermediate `.tar` file on disk in the middle—is tedious and wastes disk I/O. In the next lesson, we will see how `tar` bridges directly into compression engines to perform both steps in a single command.

---

## Key Takeaways

* **Core Purpose:** `gzip` shrinks single files into `.gz` archives using the DEFLATE algorithm.
* **In-Place Replacement:** By default, `gzip` deletes the original file after compressing (use `-k` to keep both).
* **Decompression:** Use `gunzip <file.gz>` or `gzip -d <file.gz>` to restore the original file.
* **Why `tar` Comes First:** Because `gzip` cannot merge directories into one file, directories must be archived into a `.tar` container before compressing.