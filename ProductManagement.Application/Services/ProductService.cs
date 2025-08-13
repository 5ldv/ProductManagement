using AutoMapper;
using ProductManagement.Application.DTO_s;
using ProductManagement.Application.DTO_s.Product;
using ProductManagement.Application.Interfaces;
using ProductManagement.Core.Entities;
using ProductManagement.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Application.Services
{
    public class ProductService(IProductRepository productRepository,
        IMapper mapper) : IProductService
    {
        private readonly IProductRepository _productRepository = productRepository;
        private readonly IMapper _mapper = mapper;

        public async Task AddAsync(AddProductDto addProductDto)
        {
            var product = _mapper.Map<Product>(addProductDto);
            await _productRepository.AddAsync(product);
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync(
            int? MinPrice = null, int? MaxPrice = null, DateTime? CreationFrom = null,
            DateTime? CreationTo = null, int? ServiceProviderId = null)
        {
            var products = await _productRepository.GetAllAsync(MinPrice, MaxPrice,
                CreationFrom, CreationTo, ServiceProviderId);

            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

    }
}
