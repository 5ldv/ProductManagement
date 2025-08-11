using ProductManagement.Application.DTO_s;
using ProductManagement.Core.Entities;


namespace ProductManagement.Application.Interfaces
{
    public interface IServiceProviderService
    {
        Task<IEnumerable<ServiceProviderDto>> GetAllAsync();
        Task AddAsync(AddServiceProviderDto addServiceProviderDto);
    }
}
