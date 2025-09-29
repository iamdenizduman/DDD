namespace Catalog.Application.RequestHandlers
{
    /// <summary>
    /// DDD'de bir kategori devre dışı bırakma işleminin sonucunu temsil eder. Bu yanıt, CategoryDeactiveRequest isteğinin işlenmesinin ardından döner ve işlemin başarılı bir şekilde tamamlandığını belirtir. Yanıt, genellikle işlemle ilgili ek bilgiler içermese de, sistemdeki diğer bileşenlerin bu değişiklikten haberdar olmasını sağlar. Bu sayede, kategori devre dışı bırakıldığında ilgili ürünlerin veya diğer bağlı varlıkların durumu da gerektiğinde güncellenebilir.
    /// </summary>
    public class CategoryDeactiveResponse  
    {
    }
}
