using Microsoft.AspNetCore.Mvc;
using tdplesson002MVC.Models;

namespace tdplesson002MVC.Controllers
{
    [Route("san-pham")]
    public class ProductController : Controller
    {
        private List<Category> categories = new List<Category>
        {
            new Category { Id = 1, Name = "Quần áo" },
            new Category { Id = 2, Name = "Túi xách" },
            new Category { Id = 3, Name = "Giày dép" }
        };

        private List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Bộ đồ bơi cho trẻ em nam", Image = "/Avatar/sp1.jfif", Price = 450000, SalePrice = 350000, CategoryId = 1, Description = "Bộ đồ bơi co giãn thoải mái cho bé nam.", Status = true, CreatedAt = DateTime.Now },
            new Product { Id = 2, Name = "Bộ đồ bơi cho trẻ em nữ", Image = "/Avatar/sp2.jfif", Price = 420000, SalePrice = 320000, CategoryId = 1, Description = "Bộ đồ bơi xinh xắn cho bé nữ.", Status = true, CreatedAt = DateTime.Now },
            new Product { Id = 3, Name = "Bộ đồ bơi từ 3-5 tuổi", Image = "/Avatar/sp3.jfif", Price = 400000, SalePrice = 300000, CategoryId = 1, Description = "Đồ bơi dành riêng cho độ tuổi 3-5.", Status = true, CreatedAt = DateTime.Now },
            new Product { Id = 4, Name = "Túi thời trang da cá sấu", Image = "/Avatar/sp4.jfif", Price = 850000, SalePrice = 700000, CategoryId = 2, Description = "Túi xách da sang trọng.", Status = true, CreatedAt = DateTime.Now }
        };

        [Route("", Name = "product_index")]
        public IActionResult Index(int? categoryId)
        {
            ViewBag.Categories = categories;

            var listProduct = products;
            if (categoryId.HasValue)
            {
                listProduct = products.Where(p => p.CategoryId == categoryId.Value).ToList();
            }

            ViewBag.Products = listProduct;
            return View();
        }
        
        [Route("chi-tiet/{id}", Name = "product_detail")]
        public IActionResult Detail(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            return View(product);
        }
    }
}
