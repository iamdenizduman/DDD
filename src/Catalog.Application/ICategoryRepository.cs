using Catalog.Domain.AggregateModels.CatalogModels;

namespace Catalog.Application
{
    /// <summary>
    /// ICategoryRepository arayüzü kategorilerle ilgili veri erişim işlemlerini tanımlar. DDD'de bir repository, bir aggregate root'un yaşam döngüsünü yönetmek için kullanılır.
    /// </summary>
    public interface ICategoryRepository : IRepository<Catagory>
    {
    }
}
