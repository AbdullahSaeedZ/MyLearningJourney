using _4__Interface_Segregation_Principle___ISP.correct.Entities;

namespace _4__Interface_Segregation_Principle___ISP.correct.Repositories;

// Composes all three segregated interfaces because Person records support full CRUD.
public class PeopleRepository : IRepository<Person>, IDeletableRepository<Person>, IUpdatableRepository<Person>
{
    private readonly List<Person> _people = new();

    public IEnumerable<Person> GetAll() => _people.AsReadOnly();
    public Person GetById(int id) => _people.FirstOrDefault(x => x.ID == id);

    public void Add(Person entity)
    {
        entity.ID = _people.Count + 1;
        _people.Add(entity);
    }

    public void Update(Person entity)
    {
        // Update logic here
    }

    public void Delete(Person entity)
    {
        _people.Remove(entity);
    }
}