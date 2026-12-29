# Making HTTP and API Requests from the Terminal with `curl`

So far in this module, we have focused on connecting to remote machines over SSH (`ssh`, `ssh-keygen`, `ssh-agent`, and `scp`). Another everyday networking task is talking directly to **web servers and APIs** from the terminal without opening a browser.

That is the job of **`curl`** (short for **client URL**). If you have ever used Swagger UI for a backend Web API, `curl` is the exact command shown in the generated request examples.

---

## 1. Checking If `curl` Is Installed

`curl` is typically preinstalled on Fedora, though it is often missing on minimal Ubuntu or Debian installations. Check whether it is available with:

```bash
curl --version
```

If it is not installed, add it with your distribution's package manager:

```bash
# Fedora
sudo dnf install curl

# Ubuntu / Debian
sudo apt install curl
```

---

## 2. Multi-Protocol Support (`man curl`)

Although `curl` is most famous for HTTP and HTTPS, it supports a wide range of transfer protocols (such as FTP, SFTP, SCP, SMTP, LDAP, and more). You can see the full list supported by your system right at the top of its manual page:

```bash
man curl
```

---

## 3. Basic Usage (Fetching a Web Page)

At its simplest, you pass a URL straight to `curl`:

```bash
curl https://www.google.com
```

Instead of saving a file to disk, `curl` sends an HTTP `GET` request and prints the **raw server response** directly to your terminal—in this case, a wall of HTML markup.

> **`curl` vs. `wget`:** In Module 13, we used `wget` to download files directly to disk. While `curl` *can* save files too, developers generally reach for `wget` when grabbing files and **`curl`** when inspecting or calling web endpoints and APIs.

---

## 4. Calling REST APIs with `curl`

Printing raw HTML from a website is only a quick demo of how `curl` works. Where it actually shines is **testing and querying REST APIs** directly from the terminal using standard HTTP methods:

* **`GET`:** Retrieve data (the default method when none is specified).
* **`POST`:** Send new data to an endpoint (for example, JSON payloads).
* **`PUT`:** Update an existing resource.
* **`DELETE`:** Remove a resource.

Instead of printing messy HTML pages, a REST API returns structured data (usually **JSON**), which makes `curl` fast and easy to use for quick debugging, checking endpoints on a local server (like `localhost`), or scripting automated checks.

A minimal example of specifying an HTTP method looks like this (sending a `GET` request to a local API endpoint):

```bash
curl -X GET http://localhost:5000/api/students
```

*(Here, `-X` lets you explicitly set the HTTP method—such as `GET`, `POST`, `PUT`, or `DELETE`—matching the format tools like Swagger generate automatically.)*