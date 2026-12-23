using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WebApi_Error_Handling_App.Data;
using WebApi_Error_Handling_App.Models;
namespace WebApi_Error_Handling_App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {

        private readonly ProductDbContext _context;
        private readonly IMemoryCache _cache;

        public ProductController(
            ProductDbContext context,
            IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            const string cacheKey = "Products_All";

            var products = await _cache.GetOrCreateAsync(
                cacheKey,
                async entry =>
                {
                    // Cache expiration: 5 minutes
                    entry.AbsoluteExpirationRelativeToNow =
                        TimeSpan.FromMinutes(5);

                    // Execute stored procedure only on cache miss
                    return await _context.Products
                        .FromSqlRaw("EXEC dbo.usp_Product_GetAll")
                        .AsNoTracking()
                        .ToListAsync();
                });

            return Ok(products);
        }



        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            string cacheKey = $"Product_{id}";

            var product = await _cache.GetOrCreateAsync(
                cacheKey,
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow =
                        TimeSpan.FromMinutes(5);

                    var products = await _context.Products
                        .FromSqlInterpolated(
                            $"EXEC dbo.usp_Product_GetById @ProductId={id}")
                        .AsNoTracking()
                        .ToListAsync();

                    return products.SingleOrDefault();
                });

            if (product == null)
                return NotFound("Product not found.");

            return Ok(product);
        }

        // POST: api/product
        [HttpPost]
        public async Task<IActionResult> Create(ProductRequest request)
        {
            var products = await _context.Products
                .FromSqlInterpolated($@"
                EXEC dbo.usp_Product_Insert
                    @ProductName={request.ProductName},
                    @Description={request.Description},
                    @Price={request.Price},
                    @StockQuantity={request.StockQuantity}")
                .AsNoTracking()
                .ToListAsync();

            var product = products.Single();

            // Invalidate product list cache
            ClearProductCache();

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.ProductId },
                product);
        }

        // PUT: api/product/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id, ProductRequest request)
        {
            var products = await _context.Products
                .FromSqlInterpolated($@"
                EXEC dbo.usp_Product_Update
                    @ProductId={id},
                    @ProductName={request.ProductName},
                    @Description={request.Description},
                    @Price={request.Price},
                    @StockQuantity={request.StockQuantity}")
                .AsNoTracking()
                .ToListAsync();

            var product = products.SingleOrDefault();

            if (product == null)
                return NotFound("Product not found.");

            // Invalidate list and individual product cache
            ClearProductCache(id);

            return Ok(product);
        }

        // DELETE: api/product/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var products = await _context.Products
                .FromSqlInterpolated(
                    $"EXEC dbo.usp_Product_Delete @ProductId={id}")
                .AsNoTracking()
                .ToListAsync();

            var deletedProduct = products.SingleOrDefault();

            if (deletedProduct == null)
                return NotFound("Product not found.");

            // Invalidate list and individual product cache
            ClearProductCache(id);

            return NoContent();
        }

        private void ClearProductCache(int? productId = null)
        {
            // Remove cached product list
            _cache.Remove("Products_All");

            // Remove individual product cache
            if (productId.HasValue)
            {
                _cache.Remove($"Product_{productId.Value}");
            }
        }

    }
}
