using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductsController:Controller
    {
        //Products
        public Product GetProductById(int id)
        {
            return new Product() { Id = 1, Name = "Iphone 18 pro max", Price = 100000 };
        }

        //public List<Product> GetProducts()
        //{
        //    return new List<Product>()
        //    {
        //    new Product() { Id = 1, Name = "P1", Price = 100 },
        //    new Product() { Id = 2, Name = "P2", Price = 200 },
        //    new Product() { Id = 3, Name = "P3", Price = 300 },
        //    new Product() { Id = 4, Name = "P4", Price = 400 },
        //    };
        //}

        [HttpGet]
        public JsonResult GetProducts()
        {
            return new JsonResult(new List<Product>()
            {
            new Product() { Id = 1, Name = "P1", Price = 100 },
            new Product() { Id = 2, Name = "P2", Price = 200 },
            new Product() { Id = 3, Name = "P3", Price = 300 },
            new Product() { Id = 4, Name = "P4", Price = 400 },
            });
        }

        [HttpGet]
        public ViewResult Index()
        {
            return new ViewResult();
        }

        public FileContentResult DownloadFile()
        {
            var bytes = System.IO.File.ReadAllBytes("wwwroot/files/TEXt.txt");
            return new FileContentResult(bytes,"application/tex");
        }

        public RedirectResult RedirectToUrl()
        {
            return new RedirectResult("https://www.google.com");
        }

        public RedirectToActionResult RedirectToAction()
        {
            return new RedirectToActionResult("RedirectToUrl", "Products", null);
        }

        //public IActionResult Test(int id)
        //{
        //    if (id == 1) return new ViewResult();
        //    else if (id == 2) return new JsonResult(new Product() { Id = 1, Name = "Iphone 18 pro max", Price = 100000 });
        //    else return new RedirectResult("https://www.google.com");

        //}

        public IActionResult Test(int id)
        {
            if (id == 1) return  View();
            else if (id == 2) return  Json(new Product() { Id = 1, Name = "Iphone 18 pro max", Price = 100000 });
            else return  Redirect("https://www.google.com");

        }
    }
}
