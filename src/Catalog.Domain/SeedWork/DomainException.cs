namespace Catalog.Domain.SeedWork
{
    /// <summary>
    /// DDD'de domain katmanında ortaya çıkan özel durumları temsil eden temel sınıf. Diğer domain özel durumları bu sınıftan türetilebilir.
    /// </summary>
    public abstract class DomainException : Exception
    {
        protected DomainException(string message) : base(message) { }
    }

}
