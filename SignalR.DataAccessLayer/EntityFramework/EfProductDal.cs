using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SignalR.DataAccessLayer.Abstract;
using SignalR.DataAccessLayer.Concrete;
using SignalR.DataAccessLayer.Repositories;
using SignalR.DtoLayer.ProductDto;
using SignalR.EntityLayer.Entities;

namespace SignalR.DataAccessLayer.EntityFramework
{
    public class EfProductDal: GenericRepository<Product>, IProductDal
    {
        public EfProductDal(SignalRContext context) : base(context)
        {
        }

        public List<Product> GetProductsWithCategories()
        {

            var values = Context.Products.Include(x => x.Category).ToList();
            return values;
        }

        public int ProductCount()
        {

            return Context.Products.Count();
            
        }

        public int ProductCountByCategoryNameHamburger()
        {

            return Context.Products.Where(x => x.CategoryID == (Context.Categories.Where(y => y.CategoryName == "Hamburger").Select
            (z => z.CategoryID).FirstOrDefault())).Count();
        }

        public int ProductCountByCategoryNameİçecek()
        {

            return Context.Products.Where(x => x.CategoryID == (Context.Categories.Where(y => y.CategoryName == "İçecek").Select
            (z => z.CategoryID).FirstOrDefault())).Count();
        }

        public string ProductNameByMaxPrice()
        {

            return Context.Products.OrderByDescending(x => x.Price).ThenBy(x => x.ProductID)
                .Select(x => x.ProductName).FirstOrDefault() ?? string.Empty;

        }

        public string ProductNameByMinPrice()
        {

            return Context.Products.OrderBy(x => x.Price).ThenBy(x => x.ProductID)
                .Select(x => x.ProductName).FirstOrDefault() ?? string.Empty;
        }

        public decimal ProductPriceAvg()
        {

            return Context.Products.Average(x => (decimal?)x.Price) ?? 0m;
        }

        public decimal ProductAvgPriceByHamburger()
        {

            return Context.Products.Where(x => x.CategoryID == (Context.Categories.Where(y => y.CategoryName == "Hamburger").
            Select(z => z.CategoryID).FirstOrDefault())).Average(w => (decimal?)w.Price) ?? 0m;
        }
    }
    
}
