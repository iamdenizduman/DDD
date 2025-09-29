using Catalog.Application;

namespace Catalog.Persistence
{
    /// <summary>
    /// DDD'de CategoryRepository sınıfı, kategori verilerine erişim ve yönetim işlemlerini gerçekleştiren bir repository sınıfıdır. Repository deseni, veri erişim katmanını soyutlayarak, uygulamanın iş mantığından veri erişim detaylarını ayırır. Bu sayede, veri kaynakları (örneğin, veritabanları, web servisleri vb.) ile etkileşim daha kolay yönetilir ve test edilebilirlik artar. CategoryRepository, kategori verilerini ekleme, güncelleme, silme ve sorgulama gibi işlemleri kapsar. Ayrıca, bu sınıf genellikle birim testlerde mock nesnelerle değiştirilebilir, böylece veri erişim katmanının bağımsız olarak test edilmesi mümkün olur.
    /// </summary>
    public class CategoryRepository : ICategoryRepository
    {
    }
}
