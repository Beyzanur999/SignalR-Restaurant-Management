using SignalR.DataAccessLayer.Abstract;
using SignalR.DataAccessLayer.Concrete;
using SignalR.DataAccessLayer.Repositories;
using SignalR.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalR.DataAccessLayer.EntityFramework
{
    public class EfCategoryDal : GenericRepository<Category>, ICategoryDal
    {
        public EfCategoryDal(SignalRContext context) : base(context)
        {
        }

        public int ActiveCategoryCount()
        {

            return Context.Categories.Where(x => x.Status == true).Count();
        }

        public int CategoryCount()
        {

            return Context.Categories.Count();
        }

        public int PassiveCategoryCount()
        {

             return Context.Categories.Where(x => x.Status == false).Count();
        }
    }
    
}
