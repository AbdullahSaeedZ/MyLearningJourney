namespace _5__Dependency_Inversion_Principle___DIP.correct.Services;

public interface IMailSender
{ 
    void Send(string to, string subject, string body);
}