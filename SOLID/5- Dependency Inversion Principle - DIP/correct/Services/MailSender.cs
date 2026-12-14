namespace _5__Dependency_Inversion_Principle___DIP.correct.Services;

public class MailSender : IMailSender
{
    private ILogger _logger;

    public MailSender(ILogger logger)
    {
        _logger = logger;
    }
    public void Send(string to, string subject, string body)
    {
        _logger.LogMessage($"sent an email to {to}");
        Console.WriteLine($"Sending email to {to} | Subject: {subject} | Body: {body}");
    }
}