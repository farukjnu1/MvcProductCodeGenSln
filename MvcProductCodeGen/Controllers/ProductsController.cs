using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MvcProductCodeGen.Extensions;
using MvcProductCodeGen.Models;

namespace MvcProductCodeGen.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public ProductsController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View(new List<ProductVm>());
        }

        public IActionResult Create()
        {
            ProductVm model = new ProductVm();
            model.Code = CommonFunc.GetProductCode();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(ProductVm model)
        {
            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
