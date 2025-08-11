using AutoMapper;
using ProductManagement.Application.DTO_s;
using ProductManagement.Application.Interfaces;
using ProductManagement.Core.Entities;
using ProductManagement.Core.Interfaces;

namespace ProductManagement.Application.Services
{
    public class ServiceProviderService
        (IServiceProviderRepository serviceProviderRepository,
        IMapper mapper) : IServiceProviderService
    {
        private readonly IServiceProviderRepository _serviceProviderRepository = serviceProviderRepository;
        private readonly IMapper _mapper = mapper;
        public async Task AddAsync(AddServiceProviderDto addServiceProviderDto)
        {
            var serviceProvider = _mapper.Map<ServiceProvider>(addServiceProviderDto);
            await _serviceProviderRepository.AddAsync(serviceProvider);

        }
        public async Task<IEnumerable<ServiceProviderDto>> GetAllAsync()
        {
            var serviceProviders = await _serviceProviderRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<ServiceProviderDto>>(serviceProviders);

        }
    }
}
