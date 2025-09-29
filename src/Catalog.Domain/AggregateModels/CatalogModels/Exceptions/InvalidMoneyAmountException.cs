using Catalog.Domain.SeedWork;

namespace Catalog.Domain.AggregateModels.CatalogModels.Exceptions
{
    /// <summary>
    /// DDD'de , bir varlığın veya değer nesnesinin iş kurallarına aykırı bir durumu temsil etmek için kullanılan özel bir istisna sınıfıdır. Application katmanında yakalanabilir ve uygun şekilde işlenebilir.
    /// </summary>
    public class InvalidMoneyAmountException : DomainException
    {
        public decimal Amount { get; }

        public InvalidMoneyAmountException(decimal amount)
            : base($"Fiyat sıfır veya negatif olamaz: {amount}")
        {
            Amount = amount;
        }
    }

}
