using _4__Interface_Segregation_Principle___ISP.correct.Entities;
using _4__Interface_Segregation_Principle___ISP.correct.Repositories;
using _4__Interface_Segregation_Principle___ISP.wrong.Entities;
using _4__Interface_Segregation_Principle___ISP.wrong.Repositories;

namespace _4__Interface_Segregation_Principle___ISP;

class Program
{
    static void Main(string[] args)
    {
        // --- 1. Testing the monolithic (fat) repository ---
        Repository_wrong<Person_wrong> db = new Repository_wrong<Person_wrong>();

        Person_wrong abdullah = new Person_wrong { Name = "Abdullah" };
        db.Add(abdullah);
        Console.WriteLine($"{abdullah.Name} has been added to DB with ID {abdullah.ID}");

        db.Delete(abdullah);
        Console.WriteLine(db.GetById(abdullah.ID) == null ? "Deleted successfully" : "Still exists");


        // =====================================================================
        // Interface Segregation Principle (ISP):
        // "No client should be forced to depend on methods it does not use."
        //
        // What does "client" mean here?
        //  a "client" is ANY code that depends on or use another code
        //
        // The Problem:
        // Suppose a business rule states: "Applicants must NEVER be deleted from the database
        // (for audit/history reasons), whereas regular People records can be deleted."
        // Because IRepository_wrong<T> bundles Read, Add, Update, and Delete into one single
        // interface, any repository implementing it is forced to expose Delete().
        //
        // Why not just create ApplicantRepository_wrong : IRepository_wrong<Applicant_wrong>
        // and either leave Delete() empty or throw NotSupportedException?
        // Because doing so immediately violates Liskov Substitution Principle (LSP)!
        // Any code accepting IRepository_wrong<Applicant_wrong> expects Delete() to actually work,
        // so throwing an exception or silently doing nothing breaks that contract.
        //
        // The Solution (ISP):
        // When an interface forces an implementing class to carry dead/unused methods, it is called
        // a "FAT interface" (low cohesion). Even if 100 classes use every method, if just ONE class
        // is forced to implement a method it doesn't need, the interface should be split.
        //
        // We SEGREGATE the fat interface into smaller, capability-focused interfaces:
        //   - IRepository<T>          -> Core operations every repository needs (GetAll, GetById, Add)
        //   - IDeletableRepository<T> -> Opt-in capability only for entities that allow deletion
        //   - IUpdatableRepository<T> -> Opt-in capability only for entities that allow updates
        //
        // Notice how this also supports Open/Closed Principle (OCP): we extend capabilities
        // by composing small interfaces on demand instead of modifying one giant interface.
        // =====================================================================

        Repository_wrong<Applicant_wrong> applicantsDB = new Repository_wrong<Applicant_wrong>();
        Applicant_wrong ahmedApplicant = new Applicant_wrong { Name = "Ahmed" };

        applicantsDB.Add(ahmedApplicant);
        applicantsDB.Delete(ahmedApplicant); // Violation: Applicants should never be deletable!


        // --- 2. After applying ISP ---
        ApplicantRepository applicantsDB1 = new ApplicantRepository();
        Applicant ahmedApplicant1 = new Applicant { Name = "Ahmed" };

        applicantsDB1.Add(ahmedApplicant1);

        // Compile-Time Safety: Delete() does not even exist on ApplicantRepository because
        // it only implements IRepository<Applicant>, NOT IDeletableRepository<Applicant>.
        // Uncommenting the line below causes a compile-time error:
        
        // applicantsDB1.Delete(ahmedApplicant1);
    }
}