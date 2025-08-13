using Microsoft.AspNetCore.Mvc;
using ProductManagement.Application.DTO_s;
using ProductManagement.Application.Interfaces;

namespace ProductManagement.Web.Controllers
{
    public class ServiceProviderController(IServiceProviderService serviceProviderIsService) : Controller
    {
        private readonly IServiceProviderService _serviceProvidersService = serviceProviderIsService;

        public async Task<IActionResult> Index()
        {
            var serviceProviders = await _serviceProvidersService.GetAllAsync();
            return View(serviceProviders);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(AddServiceProviderDto addServiceProviderDto)
        {
            if(!ModelState.IsValid)
            {
                return View(addServiceProviderDto);
            }

            await _serviceProvidersService.AddAsync(addServiceProviderDto);
            return RedirectToAction(nameof(Index));
        }
    }
}
