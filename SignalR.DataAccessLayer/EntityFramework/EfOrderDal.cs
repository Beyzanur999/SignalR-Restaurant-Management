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
   public class EfOrderDal : GenericRepository<Order>, IOrderDal
    {
        public EfOrderDal(SignalRContext context) : base(context)
        {
        }

        public int ActiveOrderCount()
        {

            return Context.Orders.Where(x => x.Description =="Müşteri Masada").Count();
        }

        public decimal LastOrderPrice()
        {

            return Context.Orders.OrderByDescending(x => x.OrderID).Take(1).Select(x => x.TotalPrice).FirstOrDefault();
        }

        public decimal TodayTotalPrice()
        {
            var startOfDay = DateTime.Today;
            var endOfDay = startOfDay.AddDays(1);
            return Context.Orders
                .Where(order => order.OrderDate >= startOfDay && order.OrderDate < endOfDay)
                .Sum(order => (decimal?)order.TotalPrice) ?? 0m;
        }

        public int TotalOrderCount()
        {

            return Context.Orders.Count();
        }
    }
    
}
