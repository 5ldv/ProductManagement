using Microsoft.AspNetCore.Mvc;
using ProductManagement.Application.DTO_s.Product;
using ProductManagement.Application.Interfaces;
using ProductManagement.Web.Models;

namespace ProductManagement.Web.Controllers
{
    public class ProductController(IProductService productService, IServiceProviderService serviceProvider) : Controller
    {
        private readonly IProductService _productService = productService;
        private readonly IServiceProviderService _serviceProvider = serviceProvider;

        public async Task<IActionResult> Index(ProductViewModel viewModel)
        {
            viewModel.ServiceProviders = await _serviceProvider.GetAllAsync();
            viewModel.Products = await _productService.GetAllAsync(
                viewModel.MinPrice, viewModel.MaxPrice,
                viewModel.CreationFrom, viewModel.CreationTo,
                viewModel.ServiceProviderId);

            return View(viewModel);
        }

        public async Task<IActionResult> Create()
        {
            var serviceProviders = await _serviceProvider.GetAllAsync();
            var viewModel = new ProductCreateViewModel
            {
                ServiceProviders = serviceProviders,
            };

            return View(viewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateViewModel model)
        {
            if(!ModelState.IsValid)
            {
                // You may need to re-populate ServiceProviders for redisplay
                model.ServiceProviders = await _serviceProvider.GetAllAsync();
                return View(model);
            }

            var addProductDto = new AddProductDto
            {
                Name = model.Product.Name,
                Price = model.Product.Price,
                ServiceProviderId = model.Product.ServiceProviderId
            };

            await _productService.AddAsync(addProductDto);

            return RedirectToAction(nameof(Index));
        }

    }
}
