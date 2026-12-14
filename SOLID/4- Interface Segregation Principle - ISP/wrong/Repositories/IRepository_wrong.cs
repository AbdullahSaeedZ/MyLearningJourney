using _4__Interface_Segregation_Principle___ISP.wrong.Entities;

namespace _4__Interface_Segregation_Principle___ISP.wrong.Repositories;


public interface IRepository_wrong<T> where T : Entity_wrong
{
    IEnumerable<T> GetAll();
    T GetById(int id);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}