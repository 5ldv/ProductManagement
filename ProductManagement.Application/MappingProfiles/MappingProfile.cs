using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using ProductManagement.Application.DTO_s;
using ProductManagement.Core.Entities;


namespace ProductManagement.Application.MappingProfiles
{
    internal class MappingProfile : Profile
    {

        public MappingProfile()
        {
            CreateMap<AddServiceProviderDto, ServiceProvider>();
            CreateMap<ServiceProvider, ServiceProviderDto>();

        }

    }

}
