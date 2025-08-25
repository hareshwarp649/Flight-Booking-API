using System.Linq.Expressions;

namespace FlightBookAPI.Infrastructure.IRepository
{
    public interface IBaseRepository<T> where T : class
    {
        T GetById(int id);
        IEnumerable<T> GetList(Expression<Func<T,bool>>? expression, string? include);

        T GetBy(Expression<Func<T,bool>> expression, string include);
    }
}
