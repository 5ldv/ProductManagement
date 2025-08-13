namespace ProductManagement.Core.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync(
            int? MinPrice, int? MaxPrice, DateTime? CreationFrom,
            DateTime? CreationTo, int? ServiceProviderId);
        Task AddAsync(Product product);
    }
}
