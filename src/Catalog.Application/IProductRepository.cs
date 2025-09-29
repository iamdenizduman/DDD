using Catalog.Domain.AggregateModels.CatalogModels;

namespace Catalog.Application
{
    /// <summary>
    /// DDD'de IProductRepository arayüzü, ürünlerle ilgili veri erişim işlemlerini tanımlar. Bir repository, bir aggregate root'un yaşam döngüsünü yönetmek için kullanılır.
    /// </summary>
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<Product>> GetByCategoryId(CategoryId categoryId);
        Task UpdateAsync(Product product);
    }
}
