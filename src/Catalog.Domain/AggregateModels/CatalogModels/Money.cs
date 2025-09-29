namespace Catalog.Domain.AggregateModels.CatalogModels
{
    /// <summary>
    /// Represents a monetary value with an amount and currency. Immutable.
    /// </summary>
    public record Money (decimal Amount, string Currency);
}
