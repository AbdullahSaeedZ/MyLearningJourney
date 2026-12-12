namespace _4__Audio_Example;
/*
 * User-Space Hardware Control on Linux: Audio & Wi-Fi (PipeWire & NetworkManager)
 *
 * - On Linux desktops, audio routing and Wi-Fi connections are managed by
 *   user-space background daemons rather than direct kernel calls:
 *   - PipeWire / WirePlumber -> Manages audio sinks, sources, and volume (CLI: wpctl)
 *   - NetworkManager         -> Manages Wi-Fi radios, scans, and connections (CLI: nmcli)
 * - In C#, we query and control these daemons using System.Diagnostics.Process
 *   with ProcessStartInfo (ArgumentList + RedirectStandardOutput = true).
 * - This exact pattern is what your local iPad utility portal will use when
 *   triggering volume changes or checking network status over HTTP.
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
        // TASK 1: Read Current Default Audio Volume (wpctl)
        // ============================================================
        // 1. Run "wpctl" with arguments: "get-volume", "@DEFAULT_AUDIO_SINK@"
        //    (RedirectStandardOutput = true, UseShellExecute = false).
        // 2. Read StandardOutput.ReadToEnd().Trim() and print the current volume
        //    (e.g., "Volume: 0.65" or "Volume: 0.65 [MUTED]").

        Console.WriteLine($"Current Default Audio Volume: {RunCommand("wpctl", "get-volume", "@DEFAULT_AUDIO_SINK@")}");
     

        // ============================================================
        // TASK 2: Adjust or Toggle Mute on Default Sink (wpctl)
        // ============================================================
        // 1. Run "wpctl" with arguments: "set-mute", "@DEFAULT_AUDIO_SINK@", "toggle"
        //    and wait for exit.
        // 2. Re-run the "get-volume" check from Task 1 (or toggle it back) to confirm
        //    the state changed.
        //    (Tip: You can also set exact volume with: set-volume @DEFAULT_AUDIO_SINK@ 0.50)

        Console.WriteLine($"Audio Muted/Unmuted {RunCommand("wpctl", "set-mute", "@DEFAULT_AUDIO_SINK@", "toggle")}");

    }
}