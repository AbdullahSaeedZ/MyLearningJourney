using _4__Interface_Segregation_Principle___ISP.correct.Entities;
namespace _4__Interface_Segregation_Principle___ISP.correct.Repositories;

// any class that need update ability then will inherit this interface
// where extending the abilities on demand
// reminds you of something familiar ??

public interface IUpdatableRepository<T> where T : Entity 
{
    void Update(T entity);
}