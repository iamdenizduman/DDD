using Catalog.Domain.Events;
using MediatR;

namespace Catalog.Application.EventHandlers
{
    /// <summary>
    /// DDD'de bir kategori devre dışı bırakıldığında tetiklenen olay. Daha detaylı anlatmak gerekirse, bu olay bir kategori durumunun "aktif"ten 
    /// "devre dışı"ya değiştiğini belirtir. Bu tür olaylar, sistemdeki diğer bileşenlerin bu değişiklikten haberdar olmasını sağlar ve gerektiğinde uygun aksiyonların alınmasına olanak tanır. Örneğin, bir kategori devre dışı bırakıldığında, bu kategoriye ait ürünlerin de satışa kapatılması gibi işlemler tetiklenebilir.
    /// </summary>
    public class CategoryDeactivatedEventHandler : INotificationHandler<CategoryDeactivatedEvent>
    {
        private readonly IProductRepository _productRepo;

        public CategoryDeactivatedEventHandler(IProductRepository productRepo)
        {
            _productRepo = productRepo;
        }

        public async Task Handle(CategoryDeactivatedEvent notification, CancellationToken cancellationToken)
        {
            var products = await _productRepo.GetByCategoryId(notification.CategoryId);
            foreach (var p in products)
            {
                p.MarkAsInactive();
                await _productRepo.UpdateAsync(p);
            }
        }
    }

}
