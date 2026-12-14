namespace _5__Dependency_Inversion_Principle___DIP.wrong.Services;

internal class MailSender_wrong
{
    public void Send(string to, string subject, string body)
    {
        // same issue here
        var logger = new Logger_wrong();
        logger.LogMessage($"sending an email to {to}");
        Console.WriteLine($"Sending email to {to} | Subject: {subject} | Body: {body}");
    }
}