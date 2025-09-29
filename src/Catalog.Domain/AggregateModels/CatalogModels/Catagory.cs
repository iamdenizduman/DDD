using Catalog.Domain.Events;
using Catalog.Domain.SeedWork;

namespace Catalog.Domain.AggregateModels.CatalogModels
{
    /// <summary>
    /// Kategori sınıfı, ürün kategorilerini temsil eder. DDD'de görevi bir Aggregate Root olarak hizmet vermektir. Bu sınıf içerisinde kategori ile ilgili iş kuralları ve davranışlar tanımlanabilir.
    /// <summary/>
    public class Catagory : BaseEntity, IAggregateRoot
    {
        // ekle
        public string Name { get; private set; }
        public string Description { get; private set; }
        public string ImageUrl { get; private set; }
        public int? ParentCategoryId { get; private set; }
        public Catagory? ParentCategory { get; private set; }
        public List<Catagory> SubCategories { get; private set; } = new List<Catagory>();
        public List<Product> Products { get; private set; } = new List<Product>();
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }
        public bool IsActive { get; private set; }

        private Catagory() { } // EF Core için parametresiz constructor

        // constructor
        public Catagory(string name, string description, string imageUrl, int? parentCategoryId = null)
        {
            Name = name;
            Description = description;
            ImageUrl = imageUrl;
            ParentCategoryId = parentCategoryId;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
            IsActive = true;
        }
        // update method
        public void Update(string name, string description, string imageUrl, int? parentCategoryId = null)
        {
            Name = name;
            Description = description;
            ImageUrl = imageUrl;
            ParentCategoryId = parentCategoryId;
            UpdatedAt = DateTime.UtcNow;
        }
        // deactivate method

        public void Deactivate()
        {
            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }
        // activate method
        public void Activate()
        {
            IsActive = true;
            UpdatedAt = DateTime.UtcNow;

            AddDomainEvent(new CategoryActivatedEvent(new CategoryId(Guid.NewGuid())));
        }
        // change parent category method
        public void ChangeParentCategory(int? parentCategoryId)
        {
            ParentCategoryId = parentCategoryId;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
