using System.Globalization;

namespace _4__Linux_Virtual_Files_Proc_And_Sys;

/*
 * Linux Virtual Filesystems (/proc & /sys)
 *
 * - Unlike Windows—where reading hardware, memory, or uptime requires Win32 C
 *   functions and structs—Linux exposes live kernel and hardware data as plain
 *   text files in RAM ("virtual files").
 * - Because they are virtual files, C# reads them using standard File.ReadLines()
 *   or File.ReadAllText()—no P/Invoke or native libraries required.
 * - Two main virtual filesystems:
 *   - /proc -> Kernel, CPU, memory, and process stats (e.g., /proc/meminfo, /proc/uptime)
 *   - /sys  -> Hardware, devices, thermal zones, and power/battery info (/sys/class/...)
 */

using System;
using System.IO;
using System.Linq;


internal static class Program
{
    private static void Main()
    {
        // ============================================================
        // TASK 1: Read RAM Info from /proc/meminfo
        // ============================================================
        // 1. Read "/proc/meminfo" using File.ReadLines().
        // 2. Filter and print the lines starting with "MemTotal:" and "MemAvailable:".
        //    (Notice the values are plain text in kB—no Win32 structs needed.)

        IEnumerable<string> ramInfo = File.ReadLines("/proc/meminfo")
            .Where(line => line.StartsWith("MemTotal") || line.StartsWith("MemAvailable"));

        Console.WriteLine(string.Join(Environment.NewLine, ramInfo));

        // ============================================================
        // TASK 2: Read System Uptime from /proc/uptime
        // ============================================================
        // 1. Read "/proc/uptime" using File.ReadAllText().
        // 2. It contains two space-separated numbers (e.g., "14235.42 98123.10"):
        //    the first number is total seconds since boot.
        // 3. Parse that first number into a double, convert it with
        //    TimeSpan.FromSeconds(...), and print how long your PC has been on.

        string[] upTime = File.ReadAllText("/proc/uptime").Split(" ");
        Console.WriteLine($"time since boot: {TimeSpan.FromSeconds(Convert.ToDouble(upTime[0]))}");

        // ============================================================
        // TASK 3: Inspect Hardware / Power Devices in /sys/class
        // ============================================================
       
        // 1. Read "/sys/class/dmi/id/board_vendor" and "board_name" (if they exist)
        //    using File.ReadAllText() to print your motherboard manufacturer and model.

        Console.WriteLine($"board vendor name: " + File.ReadAllText("/sys/class/dmi/id/board_vendor"));

    }
}