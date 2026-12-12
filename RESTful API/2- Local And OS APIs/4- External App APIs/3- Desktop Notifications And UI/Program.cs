namespace _3__Desktop_Notifications_And_UI;
/*
 * User-Space & Desktop App APIs on Linux (Process CLI & D-Bus Wrappers)
 *
 * - Unlike kernel/libc APIs (Part 02), desktop features like notifications,
 *   clipboard, and UI dialogs belong to user-space daemons and apps running on
 *   top of your Wayland/Niri session.
 * - On Windows, you often use COM Interop or WinRT/Win32 UI APIs.
 * - On Linux, desktop tools expose clean CLI frontends (which talk to D-Bus
 *   or Wayland protocols under the hood). In C#, we invoke them via
 *   System.Diagnostics.Process (ProcessStartInfo) with ArgumentList and
 *   RedirectStandardOutput = true.
 * - Common desktop tools used here:
 *   - notify-send -> Sends desktop notifications via D-Bus (mako/dunst/swaync)
 *   - wl-copy / wl-paste -> Reads and writes the Wayland clipboard
 *   - zenity (or rofi) -> Pops up native GUI dialogs/menus from a console app
 */

using System;
using System.Diagnostics;

internal static class Program
{
    public static string RunCommand(string command, params string[] args)
    {
        ProcessStartInfo info = new ProcessStartInfo()
        {
            FileName = command,
            RedirectStandardOutput = true,
            UseShellExecute = false
        };

        foreach (string arg in args)
        {
            info.ArgumentList.Add(arg);
        }
        
        using Process pr = Process.Start(info);
        string output = pr.StandardOutput.ReadToEnd();
        pr.WaitForExit();
        return output.Trim();

    }
    
    private static void Main()
    {
        // ============================================================
        // TASK 1: Trigger a Desktop Notification (notify-send)
        // ============================================================
        // 1. Use Process.Start with ProcessStartInfo for "notify-send".
        // 2. Use startInfo.ArgumentList.Add(...) to pass a title and body
        //    (e.g., "C# Desktop API" and "Hello from .NET on Linux!").
        //    (Using ArgumentList avoids shell-escaping bugs.)

        RunCommand("notify-send", "testing the external api", "body comes here .....");

        // ============================================================
        // TASK 2: Read & Write the Wayland Clipboard (wl-copy / wl-paste)
        // ============================================================
        // 1. Run "wl-copy" with ArgumentList.Add("Copied from C#!") and wait for exit.
        // 2. Run "wl-paste" with RedirectStandardOutput = true and UseShellExecute = false,
        //    read StandardOutput.ReadToEnd(), and print what is currently in your clipboard.

        RunCommand("wl-copy", "testing copy command");
        Console.WriteLine("clipboard: " + RunCommand("wl-paste"));


        // ============================================================
        // TASK 3: Launch a Quick GUI Prompt (rofi or zenity)
        // ============================================================
        // 1. Spawn either:
        //    - "rofi" with args: "-dmenu", "-p", "Enter note:" (write options to StandardInput)
        //    - OR "zenity" with args: "--entry", "--text=Enter a quick note:"
        // 2. Capture StandardOutput and print whatever text you typed into the popup.

        RunCommand("rofi", "-dmenu", "-p");
    }
}