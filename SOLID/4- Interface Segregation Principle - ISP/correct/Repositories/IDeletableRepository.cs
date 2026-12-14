using _4__Interface_Segregation_Principle___ISP.correct.Entities;

namespace _4__Interface_Segregation_Principle___ISP.correct.Repositories;

// Any repository that needs deletion capability opts in by implementing this interface,
// extending its abilities on demand.
// (This connects directly to OCP—extending behavior through small, composable contracts
// without modifying existing interfaces—and mirrors .NET's IEnumerable -> ICollection -> IList design.)
public interface IDeletableRepository<T> where T : Entity
{
    void Delete(T entity);
}