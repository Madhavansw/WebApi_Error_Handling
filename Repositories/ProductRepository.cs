using Microsoft.EntityFrameworkCore;
using WebApi_Error_Handling_App.Data;
using WebApi_Error_Handling_App.Models;

namespace WebApi_Error_Handling_App.Repositories
{
    public interface IProductRepository
{
    Task<Product?> GetAsync(int id, CancellationToken ct);
    Task UpdateAsync(Product product, CancellationToken ct);
}

public class ProductRepository(ProductDbContext db) : IProductRepository
{
    public Task<Product?> GetAsync(int id, CancellationToken ct) =>
        db.Products
          .AsNoTracking()
          .FirstOrDefaultAsync(p => p.ProductId == id, ct);

    public Task UpdateAsync(Product product, CancellationToken ct) =>
        db.Products
          .Where(p => p.ProductId == product.ProductId)
          .ExecuteUpdateAsync(s => s
              .SetProperty(p => p.ProductName, product.ProductName)
              .SetProperty(p => p.Description, product.Description)
              .SetProperty(p => p.Price, product.Price), ct);
}
}
