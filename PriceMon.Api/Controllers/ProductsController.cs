using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PriceMon.Core.Entities;
using PriceMon.Infrastructure.Data;

namespace PriceMon.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return await _context.Products.Include(p => p.PriceHistory).ToListAsync();
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Product>>> SearchProducts([FromQuery] string query)
        {
            return await _context.Products
                .Include(p => p.PriceHistory)
                .Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToListAsync();
        }

        [HttpGet("top-movers")]
        public async Task<ActionResult<object>> GetTopMovers()
        {
            var products = await _context.Products
                .Include(p => p.PriceHistory)
                .ToListAsync();

            var movers = products
                .Select(p => new
                {
                    Product = p,
                    Change = CalculatePriceChange(p.PriceHistory)
                })
                .Where(p => p.Change.HasValue)
                .OrderByDescending(p => p.Change)
                .ToList();

            var gainers = movers.Take(10).ToList();
            var losers = movers.AsEnumerable().Reverse().Take(10).ToList();

            return new { gainers, losers };
        }

        private decimal? CalculatePriceChange(List<PriceRecord> priceHistory)
        {
            if (priceHistory.Count < 2)
            {
                return null;
            }

            var latestPrice = priceHistory.OrderByDescending(p => p.Timestamp).First();
            var olderPrice = priceHistory.OrderByDescending(p => p.Timestamp).Skip(1).First();

            return (latestPrice.Price - olderPrice.Price) / olderPrice.Price * 100;
        }

        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProducts), new { id = product.Id }, product);
        }
    }
}
