namespace _1__Single_Responsiblity_Principle___SRP;

// now this class is only concerned about a single responsibility
// which now has a high cohesion

public class JobVacancyManager_Correct
{
    public int CreateNewVacancy(string jobTitle, string jobDescription)
    {
        return -1;
    }

    public bool UpdateVacancy(int vacancyID, string jobTtile, string jobDescription)
    {
        return false;
    }
}