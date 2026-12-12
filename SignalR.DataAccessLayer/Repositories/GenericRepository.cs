using SignalR.DataAccessLayer.Abstract;
using SignalR.DataAccessLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalR.DataAccessLayer.Repositories
{
    public class GenericRepository<T> : IGenericDal<T> where T : class
    {
        protected readonly SignalRContext Context;
        public GenericRepository(SignalRContext context)
        {
            Context = context;
        }

        public void Add(T entity)
        {
            Context.Add(entity);
            Context.SaveChanges();
        }

        public void Delete(T entity)
        {
            Context.Remove(entity);
            Context.SaveChanges();
        }

        public T GetById(int id)
        {
            return Context.Set<T>().Find(id);
        }

        public List<T> GetListAll()
        {
            return Context.Set<T>().ToList();
        }

        public void Update(T entity)
        {
           Context.Update(entity);
            Context.SaveChanges();
        }
    }
    
}
