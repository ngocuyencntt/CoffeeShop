using Microsoft.AspNetCore.Mvc;
using CoffeeShop.Models.Interfaces;

namespace CoffeeShop.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;

        public ProductController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Shop()
        {
            return View(_productRepository.GetAllProducts());
        }
    }
}
