using Microsoft.EntityFrameworkCore;
using RedisCashePOC.Application.Interfaces;
using RedisCashePOC.Domain.Entities;
using System;

namespace RedisCashePOC.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;
        public ProductRepository(ApplicationDbContext applicationDbContext)
        {
            _context = applicationDbContext;
        }
        public async Task AddAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync([id]);
            if (product is not null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IReadOnlyList<Product>> GetAllAsync() => await _context.Products.AsNoTracking().ToListAsync();
     
        public async Task<Product?> GetByIdAsync(int id) => await _context.Products.FindAsync([id]);
      

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }
    }
}
