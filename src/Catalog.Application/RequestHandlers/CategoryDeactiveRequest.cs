using MediatR;

namespace Catalog.Application.RequestHandlers
{
    /// <summary>
    /// DDD'de bir kategori devre dışı bırakma isteğini temsil eder. Bu istek, belirli bir kategorinin sistemdeki durumunu "aktif"ten "devre dışı"ya değiştirmek için kullanılır. Bu tür istekler, genellikle kullanıcıların veya sistem yöneticilerinin belirli kategorileri geçici olarak devre dışı bırakmak istediklerinde tetiklenir. İstek işlendiğinde, ilgili kategoriye ait ürünlerin de uygun şekilde güncellenmesi gerekebilir.
    /// </summary>
    public class CategoryDeactiveRequest : IRequest<CategoryDeactiveResponse>
    {        
    }
}
