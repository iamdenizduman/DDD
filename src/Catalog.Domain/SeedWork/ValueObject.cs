namespace Catalog.Domain.SeedWork
{
    /// <summary>
    /// Value Object (Değer Nesnesi) temel sınıfı. Kimliğe sahip olmayan nesneler için kullanılır. Kimlik yerine, nesnenin özellikleri ile tanımlanır.
    ///  Value Object'ler genellikle immutable (değiştirilemez) olarak tasarlanır.,
    ///  Record sınıfları C# 9.0 ile birlikte gelen ve Value Object'lerin oluşturulmasını kolaylaştıran bir özelliktir. Record sınıfları, otomatik olarak Equals ve GetHashCode metodlarını uygular ve özelliklerin değerlerine göre karşılaştırma yapar. Bu, Value Object'lerin eşitlik kontrolünü basitleştirir ve kodun daha okunabilir olmasını sağlar. Record sınıfları ayrıca, with ifadesi ile kolayca kopyalanabilir ve yeni özellik değerleri atanabilir. Bu, immutable Value Object'lerin oluşturulmasını ve yönetilmesini kolaylaştırır. 
    /// </summary>
    public abstract class ValueObject
    {
        protected static bool EqualOperator(ValueObject left, ValueObject right)
        {
            if (ReferenceEquals(left, null) ^ ReferenceEquals(right, null))
            {
                return false;
            }
            return ReferenceEquals(left, right) || left.Equals(right);
        }

        protected static bool NotEqualOperator(ValueObject left, ValueObject right)
        {
            return !(EqualOperator(left, right));
        }

        protected abstract IEnumerable<object> GetEqualityComponents();

        public override bool Equals(object obj)
        {
            if (obj == null || obj.GetType() != GetType())
            {
                return false;
            }

            var other = (ValueObject)obj;

            return this.GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
        }

        public override int GetHashCode()
        {
            return GetEqualityComponents()
                .Select(x => x != null ? x.GetHashCode() : 0)
                .Aggregate((x, y) => x ^ y);
        }

        public ValueObject GetCopy()
        {
            return MemberwiseClone() as ValueObject;
        }
    }
}
