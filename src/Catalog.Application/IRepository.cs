using Catalog.Domain.SeedWork;

namespace Catalog.Application
{
    /// <summary>
    /// IRepository, domain modelindeki aggregate root'lar için bir repository arayüzünü temsil eder. Repository'ler, veri erişim katmanını soyutlayarak, domain modelinin veri kaynaklarından bağımsız olmasını sağlar. Bu sayede, domain modeli sadece iş mantığına odaklanabilir ve veri erişim detaylarıyla ilgilenmez. Repository'ler, aggregate root'ların oluşturulması, güncellenmesi, silinmesi ve sorgulanması gibi işlemleri kapsar. 
    /// <summary/>
    public interface IRepository<T>
        where T : IAggregateRoot
    {
    }
}
