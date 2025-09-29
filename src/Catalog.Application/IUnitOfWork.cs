namespace Catalog.Application
{
    /// <summary>
    /// IUnitOfWork, bir işlem (transaction) kapsamında birden fazla repository'nin birlikte çalışmasını sağlayan bir arayüzdür. Unit of Work deseni, bir işlem sırasında yapılan tüm değişikliklerin tek bir yerde toplanmasını ve bu değişikliklerin başarılı bir şekilde tamamlanması durumunda veritabanına yansıtılmasını sağlar. Bu sayede, veri tutarlılığı korunur ve işlemler arasında bağımlılıklar yönetilir. Unit of Work, genellikle bir işlem tamamlandığında tüm değişiklikleri tek seferde kaydetmek için kullanılır. 
    /// DDD mimarisinde, IUnitOfWork arayüzü, repository'lerin birlikte çalışmasını ve veri tutarlılığını sağlamak için önemli bir rol oynar.
    /// IDisposable arayüzünü implemente ederek, kaynakların doğru bir şekilde serbest bırakılmasını sağlar.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        ICategoryRepository categoryRepository { get; }
        IProductRepository productRepository { get; }
        Task<int> SaveChangesAsync();
    }
}
