using Catalog.Domain.AggregateModels.CatalogModels;
using MediatR;

namespace Catalog.Domain.Events
{
    /// <summary>
    /// DDD'de bir kategori devre dışı bırakıldığında tetiklenen olay. Daha detaylı anlatmak gerekirse, bu olay bir kategori durumunun "aktif"ten "devre dışı"ya değiştiğini belirtir. Bu tür olaylar, sistemdeki diğer bileşenlerin bu değişiklikten haberdar olmasını sağlar ve gerektiğinde uygun aksiyonların alınmasına olanak tanır. Örneğin, bir kategori devre dışı bırakıldığında, bu kategoriye ait ürünlerin de satışa kapatılması gibi işlemler tetiklenebilir.
    /// </summary>
    public class CategoryDeactivatedEvent : INotification
    {
        public CategoryId CategoryId { get; }
        public CategoryDeactivatedEvent(CategoryId categoryId) => CategoryId = categoryId;
    }
}
