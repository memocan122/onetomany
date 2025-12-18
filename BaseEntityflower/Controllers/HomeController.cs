using System.Diagnostics;
using BaseEntityflower.Data;
using BaseEntityflower.Models;
using BaseEntityflower.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaseEntityflower.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApDbContext _context;
        public HomeController(ApDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            IEnumerable<Slider>slider = _context.Sliders;
            IEnumerable<Category>categories = _context.Categories;
            IEnumerable<Product>products = _context.Products.Include(m=>m.ProductImage);
            HomeVm homeVm = new HomeVm
            {
                Sliders = slider,
                Categories = categories,
                Products = products
            };
            return View(homeVm);
        }


    }
}
