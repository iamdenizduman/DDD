namespace Catalog.Domain.AggregateModels.CatalogModels
{
    /// <summary>
    /// DDD'de Value Object (VO) olarak kullanılan CategoryId sınıfı, kategori kimliğini temsil eder. Doğrudan bir varlık (entity) değildir, ancak bir varlığın kimliğini belirtmek için kullanılır. Özetle bu sınıf, kategori kimliğini güvenli ve anlamlı bir şekilde temsil etmek için tasarlanmış bir değerdir.
    /// </summary>
    public record CategoryId(Guid Value);
}
