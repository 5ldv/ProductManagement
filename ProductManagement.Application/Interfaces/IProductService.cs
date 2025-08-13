using ProductManagement.Application.DTO_s;
using ProductManagement.Application.DTO_s.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync(
            int? MinPrice, int? MaxPrice, DateTime? CreationFrom,
            DateTime? CreationTo, int? ServiceProviderId);
        Task AddAsync(AddProductDto addProductDto);
    }
}
