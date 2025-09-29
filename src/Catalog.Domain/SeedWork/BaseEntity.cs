using MediatR;

namespace Catalog.Domain.SeedWork
{
    /// <summary>
    /// Kimliğe sahip varlıkların temel sınıfı.
    /// Entity sınıfı, kimliğe sahip varlıkların ortak özelliklerini ve davranışlarını tanımlar.
    /// </summary>
    public class BaseEntity
    {
        private List<INotification> _domainEvents;
        public IReadOnlyCollection<INotification> DomainEvents => _domainEvents?.AsReadOnly();
        public int Id { get; private set; }
        protected void AddDomainEvent(INotification eventItem)
        {
            _domainEvents ??= new List<INotification>();
            _domainEvents.Add(eventItem);
        }
        public void ClearDomainEvents() => _domainEvents?.Clear();
    }
}
