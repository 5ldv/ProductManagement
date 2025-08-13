using Microsoft.EntityFrameworkCore;
using ProductManagement.Core.Entities;
using ProductManagement.Core.Interfaces;
using ProductManagement.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Infrastructure.Repositories
{
    public class ServiceProviderRepository(AppDbContext context) : IServiceProviderRepository
    {
        private readonly AppDbContext _context = context;

        public async Task AddAsync(ServiceProvider serviceProvider)
        {
            await _context.ServiceProviders.AddAsync(serviceProvider);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<ServiceProvider>> GetAllAsync()
        {
             return await _context.ServiceProviders
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
