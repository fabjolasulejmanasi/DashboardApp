using DashboardApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DashboardApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public ReportApiController(ApplicationDbContext db) => _db = db;

        
        [HttpGet("users-count")]
        public async Task<IActionResult> GetUsersCount()
        {
            var count = await _db.Users.CountAsync();
            return Ok(new { count });
        }

        
        [HttpGet("sales-this-month")]
        public async Task<IActionResult> GetSalesThisMonth()
        {
            var now = DateTime.Now;
            var thisMonth = await _db.Orders
                .Where(o => o.OrderDate.Year == now.Year && o.OrderDate.Month == now.Month)
                .SumAsync(o => o.TotalAmount);

            var lastMonth = await _db.Orders
                .Where(o => o.OrderDate.Year == now.AddMonths(-1).Year &&
                            o.OrderDate.Month == now.AddMonths(-1).Month)
                .SumAsync(o => o.TotalAmount);

            double growth = lastMonth == 0 ? 0 :
                Math.Round((double)((thisMonth - lastMonth) / lastMonth * 100), 1);

            return Ok(new { total = thisMonth, growth });
        }

        
        [HttpGet("orders-count")]
        public async Task<IActionResult> GetOrdersCount()
        {
            var count = await _db.Orders.CountAsync();
            return Ok(new { count });
        }

      
        [HttpGet("products")]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _db.Products
                .Select(p => new { p.Id, p.Name, p.Stock, p.Price })
                .ToListAsync();
            return Ok(products);
        }

        
        [HttpGet("products/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _db.Products
                .Where(p => p.Id == id)
                .Select(p => new { p.Id, p.Name, p.Stock, p.Price })
                .FirstOrDefaultAsync();

            if (product == null)
                return NotFound(new { message = $"Produkti me ID={id} nuk u gjet!" });

            return Ok(product);
        }

        
        [HttpGet("orders-by-month")]
        public async Task<IActionResult> GetOrdersByMonth()
        {
            var data = await _db.Orders
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new {
                    year = g.Key.Year,
                    month = g.Key.Month,
                    count = g.Count()
                })
                .OrderBy(x => x.year).ThenBy(x => x.month)
                .ToListAsync();
            return Ok(data);
        }

        
        [HttpGet("orders/{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _db.Orders
                .Where(o => o.Id == id)
                .Select(o => new { o.Id, o.OrderDate, o.TotalAmount, o.UserId })
                .FirstOrDefaultAsync();

            if (order == null)
                return NotFound(new { message = $"Porosia me ID={id} nuk u gjet!" });

            return Ok(order);
        }

        
        [HttpGet("orderdetails/{id}")]
        public async Task<IActionResult> GetOrderDetailById(int id)
        {
            var detail = await _db.OrderDetails
                .Where(od => od.Id == id)
                .Select(od => new {
                    od.Id,
                    od.OrderId,
                    od.ProductId,
                    ProductName = od.Product.Name,
                    od.Quantity,
                    od.UnitPrice,
                    Total = od.Quantity * od.UnitPrice
                })
                .FirstOrDefaultAsync();

            if (detail == null)
                return NotFound(new { message = $"OrderDetail me ID={id} nuk u gjet!" });

            return Ok(detail);
        }

        
        [HttpGet("sales-by-month-2026")]
        public async Task<IActionResult> GetSales2026()
        {
            var data = await _db.Orders
                .Where(o => o.OrderDate.Year == 2026)
                .GroupBy(o => o.OrderDate.Month)
                .Select(g => new {
                    month = g.Key,
                    total = g.Sum(o => o.TotalAmount)
                })
                .OrderBy(x => x.month)
                .ToListAsync();
            return Ok(data);
        }
    }
}