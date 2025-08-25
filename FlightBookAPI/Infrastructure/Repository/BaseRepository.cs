using System.Linq.Expressions;
using FlightBookAPI.Data;
using FlightBookAPI.Infrastructure.IRepository;
using Microsoft.EntityFrameworkCore;

namespace FlightBookAPI.Infrastructure.Repository
{
    public class BaseRepository<T>:IBaseRepository<T> where T : class
    {
        protected FlightBookDbContext dbContext;

        public BaseRepository(FlightBookDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public T GetById(int id)
        {
           var exist=dbContext.Set<T>().Find(id);
            return exist == null ? null : exist;
        }

        public T GetBy(Expression<Func<T, bool>> expression, string? include)
        {
            IQueryable<T> query = dbContext.Set<T>();
            if(include != null)
            {
                query=query.Include(include);
            }
            return query.FirstOrDefault(expression);
        }

        public IEnumerable<T> GetList(Expression<Func<T, bool>> expression, string include)
        {
            IQueryable<T> Query = dbContext.Set<T>();
            if(include!= null)
            {
                Query = Query.Include(include);
            }
            if(expression!=null)
            {
                Query = Query.Where(expression);
            }
            return Query.ToList();
        }
    }
}
