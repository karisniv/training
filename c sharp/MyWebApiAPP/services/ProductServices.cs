using MyWebApiAPP.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace MyWebApiAPP.Services{
    public class ProductService{
        private readonly AppDbContext dbContext;
        public ProductService(AppDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public async Task<List<Product>> GetAllProducts()
        {
            return await dbContext.Product.ToListAsync();
        }
        public async Task<Product?> GetProductById(int id)
        {
            return await dbContext.Product.FindAsync(id);
        }
        public async Task<Product> AddProduct(Product product)
        {
            dbContext.Product.Add(product);
            await dbContext.SaveChangesAsync();
            return product;
        }
    }
}