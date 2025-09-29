using Catalog.Domain.AggregateModels.CatalogModels;
using MediatR;

namespace Catalog.Domain.Events
{
    /// <summary>
    /// DDD'de bir kategori etkinleştirildiğinde tetiklenen olay. Daha detaylı anlatmak gerekirse, bu olay bir kategori durumunun "devre dışı"dan "aktif"e değiştiğini belirtir. Bu tür olaylar, sistemdeki diğer bileşenlerin bu değişiklikten haberdar olmasını sağlar ve gerektiğinde uygun aksiyonların alınmasına olanak tanır. Örneğin, bir kategori etkinleştirildiğinde, bu kategoriye ait ürünlerin tekrar satışa açılması gibi işlemler tetiklenebilir.
    /// </summary>
    public class CategoryActivatedEvent : INotification
    {
        public CategoryId CategoryId { get; }
        public CategoryActivatedEvent(CategoryId categoryId) => CategoryId = categoryId;
    }
}
