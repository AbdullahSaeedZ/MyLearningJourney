using _4__Interface_Segregation_Principle___ISP.correct.Entities;
namespace _4__Interface_Segregation_Principle___ISP.correct.Repositories;


// here we made this interface as the base, in which all inheritors will DEFINITELY need those methods
// and the rest is dependent on the class need
public interface IRepository<T> where T : Entity
{
    IEnumerable<T> GetAll();
    T GetById(int id);
    void Add(T entity);
}