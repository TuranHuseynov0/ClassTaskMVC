using Microsoft.AspNetCore.Mvc;
using PustokClassTask.DAL;
using PustokClassTask.Models;
using PustokClassTask.ViewModels;

namespace PustokClassTask.Controllers
{
    public class HomeController : Controller
    {
        public readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            
            //List<Product> products = new List<Product>
            //{
            //    new Product {Author = "Author 1", Description = "Description 1", Price = 10 },
            //    new Product {Author = "Author 2", Description = "Description 2", Price = 20 },
            //    new Product {Author = "Author 3", Description = "Description 3", Price = 30 }
            //};

            //_context.AddRange(products);
            //_context.SaveChanges();

            HomeVM vm = new HomeVM { Products = _context.Products.ToList() };

            return View(vm);
        }
    }
}
