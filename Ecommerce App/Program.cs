
ECommerceApp - Full Project Code
====================
Models/Product.cs
====================
using System.ComponentModel.DataAnnotations;
namespace ECommerceApp.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public double Price { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
====================
Models/Category.cs
====================
namespace ECommerceApp.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Product> Products { get; set; }
    }
}
====================
Data/ApplicationDbContext.cs
====================
using Microsoft.EntityFrameworkCore;
using ECommerceApp.Models;
namespace ECommerceApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options)
            : base(options) { }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
====================
Services/IProductService.cs
====================
using ECommerceApp.Models;
namespace ECommerceApp.Services
{
    public interface IProductService
    {
        List<Product> GetAll();
        List<Product> Search(string searchTerm);
        List<Product> FilterByCategory(int categoryId);
        List<Product> GetTopExpensive(int count);
        double GetTotalPrice();
    }
}
====================
Services/ProductService.cs
====================
using ECommerceApp.Data;
using ECommerceApp.Models;
using Microsoft.EntityFrameworkCore;
namespace ECommerceApp.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }
        public List<Product> GetAll()
        {
            return _context.Products
                .Include(p => p.Category)
                .ToList();
        }
        public List<Product> Search(string searchTerm)
        {
            return _context.Products
                .Where(p => p.Name.Contains(searchTerm))
                .ToList();
        }
        public List<Product> FilterByCategory(int categoryId)
        {
            return _context.Products
                .Where(p => p.CategoryId == categoryId)
                .ToList();
        }
        public List<Product> GetTopExpensive(int count)
        {
            return _context.Products
                .OrderByDescending(p => p.Price)
                .Take(count)
                .ToList();
        }
        public double GetTotalPrice()
        {
            return _context.Products
                .Sum(p => p.Price);
        }
    }
}
====================
Controllers/ProductsController.cs
====================
using Microsoft.AspNetCore.Mvc;
using ECommerceApp.Services;
namespace ECommerceApp.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        public IActionResult Index()
        {
            var products = _productService.GetAll();
            return View(products);
        }
        public IActionResult Search(string term)
        {
            var data = _productService.Search(term);
            return View("Index", data);
        }
        public IActionResult TopProducts()
        {
            var data = _productService.GetTopExpensive(5);
            return View("Index", data);
        }
    }
}
====================
Program.cs
====================
using ECommerceApp.Data;
using ECommerceApp.Services;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IProductService, ProductService>();
var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}");
app.Run();
====================
appsettings.json
====================
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=ECommerceDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}