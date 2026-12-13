namespace _1__Single_Responsiblity_Principle___SRP;

public class ApplicationManager_Correct
{
    public int AddApplication(string applicantName, int vacancyID)
    {
        return -1;
    }

    public bool RemoveApplication(string applicantName, int vacanyID)
    {
        return false;
    }
    
    // this is just a private helper here, not taking responsibility of mail services
    // we are just calling and reaching to a mail class
    // if we do the mail logic here then we violate the principle
    private bool SendApplicationConfirmationMail(string applicantName, int vacanyID)
    {
        // now no specific mail logic here, we are just calling another class with its responsibility
        Mail_Correct mailService = new Mail_Correct();
        return mailService.SendMail("confirmed", "thanks");
    }

    private bool SendApplicationRemovalMail(string applicantName, int vacanyID)
    {
        // now no logic here, we are just calling another class with its responsibility
        Mail_Correct mailService = new Mail_Correct();
        return mailService.SendMail("Removed", "thanks");
    }
}