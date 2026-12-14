namespace _5__Dependency_Inversion_Principle___DIP.correct.Services;

public class LoggerFactory
{
    public static ILogger CreateLogger() => new Logger();
}