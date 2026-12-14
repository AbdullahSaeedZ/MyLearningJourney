namespace _5__Dependency_Inversion_Principle___DIP.correct.Services;

public class MailSenderFactory
{
    public static IMailSender CreateMailSender(ILogger logger) => new MailSender(logger);
}