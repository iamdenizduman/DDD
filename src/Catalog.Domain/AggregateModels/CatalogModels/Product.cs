using Catalog.Domain.AggregateModels.CatalogModels.Exceptions;
using Catalog.Domain.SeedWork;

namespace Catalog.Domain.AggregateModels.CatalogModels
{
    /// <summary>
    ///  Product sınıfı ürün bilgilerini temsil eder. DDD'de bir aggregate root olabilir. İçerisinde ürünle ilgili özellikler ve davranışlar bulunabilir. 
    /// </summary>
    public class Product : BaseEntity, IAggregateRoot
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public CategoryId CategoryId { get; private set; } // VO
        public Money Money { get; private set; }          // VO
        public bool IsActive { get; set; }
        private Product() { } // EF Core için

        public Product(string name, string description, CategoryId categoryId, Money money)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidMoneyAmountException(amount: money.Amount);


            Name = name;
            Description = description;
            CategoryId = categoryId;

            if (money.Amount <= 0)
                throw new InvalidMoneyAmountException(amount: money.Amount);


            Money = money;
            IsActive = true;
        }

        public void UpdatePrice(Money newMoney)
        {
            if (newMoney.Amount <= 0)
                throw new InvalidMoneyAmountException(amount: newMoney.Amount);
            Money = newMoney;
        }

        public void UpdateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Ürün adı boş olamaz.", nameof(name));
            Name = name;
        }

        // Ürünü pasif yapar
        public void MarkAsInactive()
        {
            IsActive = false;
        }

        // ürünü aktif yapar
        public void MarkAsActive()
        {
            IsActive = true;
        }
    }
}
