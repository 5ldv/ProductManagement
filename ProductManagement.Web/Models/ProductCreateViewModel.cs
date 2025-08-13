using ProductManagement.Application.DTO_s;
using ProductManagement.Application.DTO_s.Product;
namespace ProductManagement.Web.Models
{
    public class ProductCreateViewModel
    {
        public AddProductDto Product { get; set; } = new();
        public IEnumerable<ServiceProviderDto> ServiceProviders { get; set; } = [];
    }
}