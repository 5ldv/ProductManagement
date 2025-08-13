using ProductManagement.Application.DTO_s;
using ProductManagement.Application.DTO_s.Product;
namespace ProductManagement.Web.Models
{
    public class ProductViewModel
    {
        public IEnumerable<ProductDto> Products { get; set; } = new List<ProductDto>();
        public int? MinPrice { get; set; }
        public int? MaxPrice { get; set; }
        public DateTime? CreationFrom { get; set; }
        public DateTime? CreationTo { get; set; }
        public int? ServiceProviderId { get; set; }
        public IEnumerable<ServiceProviderDto> ServiceProviders { get; set; } = [];
    }
}