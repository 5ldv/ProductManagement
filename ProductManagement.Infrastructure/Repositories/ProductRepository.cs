using Microsoft.EntityFrameworkCore;
using ProductManagement.Core.Interfaces;
using ProductManagement.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Infrastructure.Repositories
{
    public class ProductRepository(AppDbContext context) : IProductRepository
    {
        private readonly AppDbContext _context = context;

        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<Product>> GetAllAsync(int? MinPrice, int? MaxPrice,
            DateTime? CreationFrom, DateTime? CreationTo, int? ServiceProviderId)
        {

            var Products = _context.Products.Include(p => p.ServiceProvider).AsQueryable();

            if(MinPrice.HasValue)
                Products = Products.Where(p => p.Price >= MinPrice.Value);

            if(MaxPrice.HasValue)
                Products = Products.Where(p => p.Price <= MaxPrice.Value);

            if(CreationFrom.HasValue)
                Products = Products.Where(p => p.CreationDate.Date >= CreationFrom.Value.Date);

            if(CreationTo.HasValue)
                Products = Products.Where(p => p.CreationDate.Date <= CreationTo.Value.Date);

            if(ServiceProviderId.HasValue)
                Products = Products.Where(p => p.ServiceProviderId == ServiceProviderId.Value);

            var res = Products.AsNoTracking().ToQueryString();
            return await Products.AsNoTracking().ToListAsync();

        }

    }
}
