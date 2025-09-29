# DDD (Domain Driven Design)

Domain Driven Design, business iş mantığı üzerine odaklayarak tasarlama üzerine kurulan yaklaşımdır. Ubiquitous Language ile iş ekibi ve yazılım ekibinin aynbı dili konuşması hedeflenmiştir. İş terimler kod tarafında da kullanılarak ekipteki herkesi anlayabileceği seviyeye indirgemek amaçtır. Bounded Context ile bağlam sınırlandırılmıştır, domain sub domainlere ayrılmaktadır, örneğin e-ticaret mikroservisinde müşteri yönetimi, ürün yönetimi şeklinde contextlerine göre servislere ayrılır.

Yazılımsal Terimler;

- Aggregate Root: Repository'ler ile konuşan birden fazla entity içinde barındırabilen transaction bütünlüğünü sağlamak açısından ilişkili entity'leri tek bir sınıfta süreçlerini yöneten sınıftır. Entity'ler kendi aralarında haberleşmek yerine bağlı oldukları root aracılığıyla iletişime geçebilirler.
- Entities: Kendine ait benzersiz kimliği olan veritabanında tutulmak amacıyla yazılan sınıflar.
- Value Objects: Değer nesneleri, benzersiz kimliği yoktur, içerisinde değerler kıyaslanarak eşit mi kontrolü yapılır. Doğrudan db'de tablosu yoktur ama db'de tablosu olan kayıtlara ek sütun olarak eklenebilir. C#'da record ile uygulanabilir.
- Repositories: Aggregate'ler üzerinden veri alışverişi yapan sınıflar.

## Kodsal Notlar

- Yalnızca aggregate sınıfları repo ile konuşabilir, sadece entity olan sınıfların konuşması kuralı bozar.
- Aggregate sınıflarının base sınıflarında DomainEvents'ler için add,clear,get metotları implemente edilir. Amaç business'i domain içinde tutmak.
- ValueObject'ler eskiden abstract class şeklinde yazılır eşitlik kontrol metotları yazılırdı artık record keyword'ü bu işlevi görüyor.
- Event'ler MediatR ile INotification şeklinde geçmiş zaman ekli tanımlanır. (categoryActivatedEvent gibi)
- Eklenen eventler aggregate root içerisindeki business'larda domainEvent listesine eklenir.
- Application katmanında requesti karşılayan sınıf son olarak üzerinde çalıştığı aggregateRoot için domainEventleri publish eder.
- Application katmanına eventHandler sınıfı INotificationHandler içerisinde türü event olacak şekilde yazılıp handle edilebilir.
