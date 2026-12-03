using System;
using System.Collections.Generic;
using System.Text;
using Entity;
using Microsoft.EntityFrameworkCore;
using repository.Entity;

namespace repository
{
    //The assignment asks for a product search with LINQ: filter by description, minimum and maximum price and category ids, page with Skip and Take, and return the total count with CountAsync
    public class ProductRepository:IProductRepository
    {
        MyStoreContext _dbContext;

        public ProductRepository(MyStoreContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<Product>> GetAllProducts()
        {


            List<Product> products= await _dbContext.Products.Include(p=>p.Category).ToListAsync();
            return products;

        }
    }
}
