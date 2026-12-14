namespace _5__Dependency_Inversion_Principle___DIP.correct.Services;

public class Logger : ILogger
{
    public void LogMessage(string message)
    {
        // Here we reach the bottom of the dependency chain (low-level .NET framework file I/O),
        // so concrete framework usage is expected here.
        using var stream = new StreamWriter("Log.txt", true);
        stream.WriteLine(message);
    }
}