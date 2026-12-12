namespace _3__Calling_Linux_Libc_With_PInvoke;

/*
 * P/Invoke on Linux (libc.so.6)
 *
 * - C# runs in the managed .NET runtime, while OS functions live in unmanaged
 *   native C libraries (kernel32.dll/user32.dll on Windows, libc.so.6 on Linux).
 * - P/Invoke ([DllImport]) lets C# call those native C functions directly by
 *   matching their exact name, parameter types, and return type.
 * - Common libc methods we can call here include:
 *   - getpid()  -> current Process ID (similar to Win32 GetCurrentProcessId)
 *   - gettid()  -> current native Thread ID (similar to Win32 GetCurrentThreadId)
 *   - getuid()  -> current Linux User ID
 *   - time()    -> current Unix timestamp in seconds
 */

using System;
using System.Runtime.InteropServices;

internal static class Program
{
    // ============================================================
    // EXAMPLE P/Invoke Declaration
    // ============================================================
    [DllImport("libc.so.6")]
    private static extern int getpid();

    // ============================================================
    // YOUR TURN: Declare the remaining 3 P/Invoke methods below
    // ============================================================
    // 1. gettid -> returns int, takes no parameters
    // TODO: Declare gettid() here
    [DllImport("libc.so.6")]
    private static extern int gettid();

    // 2. getuid -> returns uint, takes no parameters
    // TODO: Declare getuid() here
    [DllImport("libc.so.6")]
    private static extern int getuid();

    // 3. time -> returns long, takes (IntPtr tloc)
    // TODO: Declare time(IntPtr tloc) here
    [DllImport("libc.so.6")]
    private static extern long time(IntPtr tloc);

    private static void Main()
    {
        // ============================================================
        // TASK 1: Process & Thread IDs
        // ============================================================
        // Call getpid() and gettid(), and print them alongside Environment.ProcessId.
        // In Linux, a thread is treated as a lightweight process, so for the main thread, both IDs below are the same.
        Console.WriteLine($"Native libc method, thread id: {gettid()} , process id: {getpid()}");


        // ============================================================
        // TASK 2: User ID & Unix Timestamp
        // ============================================================
        // Call getuid() and time(IntPtr.Zero), and print both values.
        // Compare time(IntPtr.Zero) with DateTimeOffset.UtcNow.ToUnixTimeSeconds().
        Console.WriteLine($"Native libc method, user id: {getuid()} , time: {time(IntPtr.Zero)}");
    }
}