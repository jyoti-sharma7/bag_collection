using BagCollection.DataAccess.Data;
using BagCollection.DataAccess.Repository.IRepository;
using BagCollection.Models;
using BagCollection.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BagCollection.DataAccess.Repository
{
    public class ShoppinCartRepository : Repository<ShoppingCart>, IShoppinCartRepository
    {
        private ApplicationDbContext _db;
        public ShoppinCartRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public int DecrementCount(ShoppingCart shoppingCart, int count)
        {
            shoppingCart.Count -= count;
            return shoppingCart.Count;
        }

        public int IncrementCount(ShoppingCart shoppingCart, int count)
        {
            shoppingCart.Count += count;
            return shoppingCart.Count;
        }
    }

}
