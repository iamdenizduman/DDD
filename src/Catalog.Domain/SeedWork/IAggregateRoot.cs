namespace Catalog.Domain.SeedWork
{
    /// <summary>
    /// Aggregate root'lar, domain modelinin tutarlılığını ve bütünlüğünü sağlamak için önemli bir rol oynar. Aggregate root, aggregate içindeki diğer varlıkların ve değer nesnelerinin durumunu kontrol eder ve bu varlıkların dış dünyaya karşı tutarlı bir şekilde temsil edilmesini sağlar.
    /// Repository'ler genellikle sadece aggregate root'lar için tanımlanır.
    /// </summary>
    public interface IAggregateRoot
    {
    }
}
