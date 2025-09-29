using Catalog.Domain.AggregateModels.CatalogModels;
using Catalog.Domain.Events;
using MediatR;

namespace Catalog.Application.RequestHandlers
{
    /// <summary>
    /// DDD'de bir kategori devre dışı bırakma isteğini işleyen handler. Bu handler, CategoryDeactiveRequest türündeki istekleri alır ve işler. İşlem sırasında, ilgili kategori devre dışı bırakıldığında tetiklenen CategoryDeactivatedEvent olayını yayınlar. Bu sayede, sistemdeki diğer bileşenler bu değişiklikten haberdar olur ve gerektiğinde uygun aksiyonları alabilirler. Handler, işlemin sonucunda CategoryDeactiveResponse türünde bir yanıt döner.
    /// </summary>
    public class CategoryDeactivateHandler : IRequestHandler<CategoryDeactiveRequest, CategoryDeactiveResponse>
    {
        private readonly IMediator _mediator;

        public CategoryDeactivateHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<CategoryDeactiveResponse> Handle(CategoryDeactiveRequest request, CancellationToken cancellationToken)
        {
            await _mediator.Publish(new CategoryDeactivatedEvent(categoryId: new CategoryId(Guid.NewGuid())), cancellationToken);
            // Aggreagate root içinde kalmış oldu.
            //Catagory catagory = new Catagory("","","");
            //foreach (var e in catagory.DomainEvents)
            //{
            //    await _mediator.Publish(e);  
            //}
            await Task.CompletedTask;
            return new CategoryDeactiveResponse();
        }
    }
}
