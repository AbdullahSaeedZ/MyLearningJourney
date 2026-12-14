namespace _5__Dependency_Inversion_Principle___DIP.wrong.Services;

internal class Logger_wrong
{
    public void LogMessage(string message)
    {
        Console.WriteLine($"[Log]: {message}");
    }
}