using _4__Interface_Segregation_Principle___ISP.correct.Entities;

namespace _4__Interface_Segregation_Principle___ISP.correct.Repositories;

// Implements only the core IRepository<Applicant> contract—no Delete() or Update() bloat.
public class ApplicantRepository : IRepository<Applicant>
{
    private readonly List<Applicant> _applicants = new();

    public IEnumerable<Applicant> GetAll() => _applicants.AsReadOnly();
    public Applicant GetById(int id) => _applicants.FirstOrDefault(x => x.ID == id);

    public void Add(Applicant entity)
    {
        entity.ID = _applicants.Count + 1;
        _applicants.Add(entity);
    }
}