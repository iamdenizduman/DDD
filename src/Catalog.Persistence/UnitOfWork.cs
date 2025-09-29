using Catalog.Application;

namespace Catalog.Persistence
{
    /// <summary>
    /// DDD'de UnitOfWork sınıfı bir işlem (transaction) kapsamında birden fazla repository'nin birlikte çalışmasını sağlayan bir sınıftır. Unit of Work deseni, bir işlem sırasında yapılan tüm değişikliklerin tek bir yerde toplanmasını ve bu değişikliklerin başarılı bir şekilde tamamlanması durumunda veritabanına yansıtılmasını sağlar. Bu sayede, veri tutarlılığı korunur ve işlemler arasında bağımlılıklar yönetilir. Unit of Work, genellikle bir işlem tamamlandığında tüm değişiklikleri tek seferde kaydetmek için kullanılır. Scope işlemi ile de methoda gerek kalmadan dispose edilebilir.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        public ICategoryRepository categoryRepository { get; }

        public IProductRepository productRepository { get; }

        public UnitOfWork(ICategoryRepository _categoryRepository)
        {
            categoryRepository = _categoryRepository;
        }

        public Task<int> SaveChangesAsync()
        {
            return Task.FromResult(1);
        }

        public void Dispose()
        {
            // context dispose
        }
    }
}
