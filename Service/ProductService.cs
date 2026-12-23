using Microsoft.Extensions.Caching.Hybrid;
using WebApi_Error_Handling_App.Models;
using WebApi_Error_Handling_App.Repositories;

namespace WebApi_Error_Handling_App.Service
{
    public class ProductService(HybridCache cache, IProductRepository repo)
    {
        private static string Key(int id) => $"product:v1:{id}";

        public async Task<Product?> GetAsync(int id, CancellationToken ct) =>
            await cache.GetOrCreateAsync(
                Key(id),
                async token => await repo.GetAsync(id, token),
                cancellationToken: ct);

        public async Task UpdateAsync(Product product, CancellationToken ct)
        {
            await repo.UpdateAsync(product, ct);
            await cache.RemoveAsync(Key(product.ProductId), ct);
        }
    }

}

