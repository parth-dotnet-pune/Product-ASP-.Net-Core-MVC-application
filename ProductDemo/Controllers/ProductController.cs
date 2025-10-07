using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using ProductDemo.Models;

namespace ProductDemo.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1001, Name = "Milk", Price = 70.00 },
            new Product { Id = 1002, Name = "Chocolate", Price = 20.00 }
        };

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult DisplayAllProducts()
        {
            return View(products);
        }

        public IActionResult DisplayProductById(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpGet]
        public IActionResult AddNewProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddNewProduct(Product newProduct)
        {
            if (ModelState.IsValid)
            {
                newProduct.Id = products.Any() ? products.Max(p => p.Id) + 1 : 1;
                products.Add(newProduct);
                return RedirectToAction(nameof(Index));
            }
            return View(newProduct);
        }

        [HttpGet]
        public IActionResult UpdateProductPrice(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost]
        public IActionResult UpdateProductPrice(int id, double newPrice)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            product.Price = newPrice;
            return RedirectToAction(nameof(DisplayAllProducts));
        }

        public IActionResult DeleteProduct(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            products.Remove(product);
            return RedirectToAction(nameof(DisplayAllProducts));
        }
    }
}
