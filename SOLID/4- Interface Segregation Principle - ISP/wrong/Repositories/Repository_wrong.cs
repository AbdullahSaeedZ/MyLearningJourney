using _4__Interface_Segregation_Principle___ISP.wrong.Entities;

namespace _4__Interface_Segregation_Principle___ISP.wrong.Repositories;



public class Repository_wrong<T> : IRepository_wrong<T> where T : Entity_wrong
{
    private List<T> _entities = new List<T>();

    public IEnumerable<T> GetAll()
    {
        return _entities.AsReadOnly();
    }

    public T GetById(int id)
    {
        return _entities.FirstOrDefault(x => x.ID == id);
    }

    public void Add(T entity)
    {
        entity.ID = _entities.Count + 1;
        _entities.Add(entity);
    }

    public void Update(T entity)
    {
        // logic here
    }

    public void Delete(T entity)
    {
        _entities.Remove(entity);
    }
}