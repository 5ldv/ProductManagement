using ProductManagement.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Core.Interfaces
{
    public interface IServiceProviderRepository
    {
        Task<IEnumerable<ServiceProvider>> GetAllAsync();
        Task AddAsync(ServiceProvider serviceProvider);
    }
}
