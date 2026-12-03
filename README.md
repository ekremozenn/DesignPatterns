# Design Patterns in C# 🧩

[![CI](https://github.com/ekremozenn/DesignPatterns/actions/workflows/ci.yml/badge.svg)](https://github.com/ekremozenn/DesignPatterns/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Patterns](https://img.shields.io/badge/patterns-16-blue)
![Tests](https://img.shields.io/badge/tests-36-brightgreen)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

**Türkçe açıklamalı**, gerçek hayattan örneklerle 16 temel GoF tasarım deseni. Her desen küçük, okunabilir bir C# örneği ve onu adım adım gösteren testlerle geliyor.

> Testler aynı zamanda dokümantasyon: bir desenin nasıl kullanıldığını görmek için `tests/` altındaki ilgili testi okuyun.

## İçindekiler

| Tür | Desen | Örnek senaryo |
| --- | --- | --- |
| 🏗️ Creational | [Singleton](#singleton) | Uygulama ayarları |
| | [Factory Method](#factory-method) | E-posta / SMS / push bildirimleri |
| | [Abstract Factory](#abstract-factory) | SQL Server ve PostgreSQL SQL lehçeleri |
| | [Builder](#builder) | E-posta mesajı oluşturma |
| | [Prototype](#prototype) | Belge şablonlarını kopyalama |
| 🧱 Structural | [Adapter](#adapter) | Eski XML banka API'sini sarmalama |
| | [Decorator](#decorator) | Repository'ye cache ve log ekleme |
| | [Facade](#facade) | Tek çağrıyla ödeme / stok / kargo |
| | [Proxy](#proxy) | Yetki kontrolü ve lazy loading |
| | [Composite](#composite) | Ürün paketleri (bundle) |
| 🔁 Behavioral | [Strategy](#strategy) | İndirim kampanyaları (%10, 3 al 2 öde) |
| | [Observer](#observer) | Fiyat düşünce haber verme |
| | [Command](#command) | Geri al / yinele (undo / redo) |
| | [Chain of Responsibility](#chain-of-responsibility) | Masraf onay zinciri |
| | [State](#state) | Sipariş durumları |
| | [Template Method](#template-method) | CSV / Markdown rapor |

---

## 🏗️ Creational (Nesne oluşturma)

### Singleton
**Ne?** Bir sınıftan uygulama boyunca tek bir örnek olmasını garanti eder.
**Ne zaman?** Paylaşılan ayarlar, cache, bağlantı havuzu.
**Dikkat:** Klasik singleton test etmeyi zorlaştırır. ASP.NET Core'da `services.AddSingleton<T>()` tercih edin. Örnekte `Lazy<T>` ile thread-safe sürüm var.
📄 [`AppSettings.cs`](src/DesignPatterns/Creational/Singleton/AppSettings.cs)

### Factory Method
**Ne?** Hangi nesnenin oluşturulacağına alt sınıflar karar verir. Ortak iş akışı üst sınıfta kalır.
**Ne zaman?** Oluşturulacak tip çalışma zamanında değişiyorsa ve çağıran kodun somut tipi bilmesi gerekmiyorsa.
```csharp
NotificationSender sender = new SmsSender();
sender.Notify("05321234567", "Siparişiniz kargoda");
```
📄 [`Notifications.cs`](src/DesignPatterns/Creational/FactoryMethod/Notifications.cs)

### Abstract Factory
**Ne?** Birbiriyle uyumlu olması gereken nesne *ailelerini* oluşturur.
**Ne zaman?** Ürünlerin karışmaması gerekiyorsa: SQL Server tırnaklamasıyla PostgreSQL sayfalaması aynı sorguda olmamalı.
```csharp
new QueryWriter(new PostgreSqlDialectFactory()).SelectPage("Orders", "CreatedAt", page: 3, pageSize: 10);
// SELECT * FROM "Orders" ORDER BY "CreatedAt" LIMIT 10 OFFSET 20
```
📄 [`SqlDialects.cs`](src/DesignPatterns/Creational/AbstractFactory/SqlDialects.cs)

### Builder
**Ne?** Karmaşık bir nesneyi adım adım kurar, en sonda tek seferde doğrular.
**Ne zaman?** Çok sayıda opsiyonel parametresi olan nesneler. Upuzun constructor'lar yerine.
```csharp
var mail = new EmailMessageBuilder()
    .From("noreply@shop.com").To("ayse@example.com")
    .Subject("Siparişiniz alındı").HtmlBody("<h1>Teşekkürler</h1>")
    .Build();
```
📄 [`EmailMessage.cs`](src/DesignPatterns/Creational/Builder/EmailMessage.cs)

### Prototype
**Ne?** Yeni nesneyi sıfırdan kurmak yerine hazır bir örneği kopyalar.
**Dikkat:** *Shallow copy* iç içe listeleri paylaşır. Testte bu klasik hata gösteriliyor. *Deep copy* her şeyi kopyalar.
📄 [`DocumentTemplate.cs`](src/DesignPatterns/Creational/Prototype/DocumentTemplate.cs)

---

## 🧱 Structural (Yapısal)

### Adapter
**Ne?** Uyumsuz bir arayüzü, uygulamanın beklediği arayüze çevirir.
**Ne zaman?** Değiştiremediğiniz eski/3. parti bir kütüphaneyi kullanırken. Örnekte XML ve kuruş ile çalışan bir banka SDK'sı, `IPaymentGateway` arkasına saklanıyor.
📄 [`PaymentGateway.cs`](src/DesignPatterns/Structural/Adapter/PaymentGateway.cs)

### Decorator
**Ne?** Bir nesneyi sarmalayarak, kodunu değiştirmeden yeni davranış ekler. Dekoratörler üst üste binebilir.
```csharp
IProductRepository repo = new LoggingProductRepository(new CachingProductRepository(new SqlProductRepository()), log);
```
**.NET'te:** `Stream` sınıfları (`BufferedStream`, `GZipStream`), Scrutor ile `services.Decorate<>()`.
📄 [`ProductRepository.cs`](src/DesignPatterns/Structural/Decorator/ProductRepository.cs)

### Facade
**Ne?** Karmaşık bir alt sisteme tek ve basit bir giriş kapısı sağlar.
**Örnek:** `PlaceOrder()` stok ayırır, ödeme alır, ödeme başarısızsa stoğu geri bırakır, kargo oluşturur ve bildirim gönderir.
📄 [`Checkout.cs`](src/DesignPatterns/Structural/Facade/Checkout.cs)

### Proxy
**Ne?** Gerçek nesneyle aynı arayüze sahip bir vekil. Erişimi kontrol eder, işi gerçek nesneye devreder.
**Örnek:** Yetkisiz kullanıcı gizli belgeye erişemez. Pahalı `DocumentStorage` ancak gerçekten gerektiğinde oluşturulur (lazy).
**.NET'te:** EF Core lazy-loading proxy'leri, `HttpClient` handler'ları.
📄 [`Documents.cs`](src/DesignPatterns/Structural/Proxy/Documents.cs)

### Composite
**Ne?** Tekil nesneleri ve gruplarını aynı şekilde ele alır (ağaç yapısı).
**Örnek:** Paket içinde paket olabilir. Fiyat hesaplaması hepsi için aynı `Price` özelliği ile yapılır.
📄 [`Catalog.cs`](src/DesignPatterns/Structural/Composite/Catalog.cs)

---

## 🔁 Behavioral (Davranışsal)

### Strategy
**Ne?** Birbirinin yerine geçebilen algoritmaları ayrı sınıflara koyar. Çalışma zamanında değiştirilebilir.
**Örnek:** %10 indirim, "3 al 2 öde", "500 TL üzeri 50 TL indirim". `if/else` zinciri yerine.
📄 [`Discounts.cs`](src/DesignPatterns/Behavioral/Strategy/Discounts.cs)

### Observer
**Ne?** Bir nesnede değişiklik olduğunda abone olan herkes haberdar edilir.
**Örnek:** .NET'in kendi `IObservable<T>` / `IObserver<T>` arayüzleriyle. Fiyat düştüğünde müşteriye bildirim, her değişiklikte audit log.
📄 [`StockAlerts.cs`](src/DesignPatterns/Behavioral/Observer/StockAlerts.cs)

### Command
**Ne?** Bir işlemi nesne haline getirir. Böylece sıraya konabilir, loglanabilir, geri alınabilir.
**Örnek:** Metin editöründe undo / redo.
📄 [`TextEditor.cs`](src/DesignPatterns/Behavioral/Command/TextEditor.cs)

### Chain of Responsibility
**Ne?** İstek, onu işleyebilecek ilk halkaya kadar zincirde ilerler.
**Örnek:** 1.000 TL'ye kadar takım lideri, 10.000'e kadar müdür, 100.000'e kadar direktör onaylar.
**.NET'te:** ASP.NET Core middleware pipeline'ı bu desenin ta kendisi.
📄 [`ExpenseApproval.cs`](src/DesignPatterns/Behavioral/ChainOfResponsibility/ExpenseApproval.cs)

### State
**Ne?** Nesnenin davranışı durumuna göre değişir. Her durum kendi sınıfında, izin verilen geçişleri kendisi belirler.
**Örnek:** Sipariş: Bekliyor → Ödendi → Kargoda → Teslim edildi. Kargodaki sipariş iptal edilemez.
📄 [`Order.cs`](src/DesignPatterns/Behavioral/State/Order.cs)

### Template Method
**Ne?** Algoritmanın adımlarını ve sırasını üst sınıf belirler. Alt sınıflar sadece değişen adımları doldurur.
**Örnek:** Aynı rapor, CSV veya Markdown olarak. Markdown, opsiyonel "toplam" satırını (hook) kullanıyor.
📄 [`Reports.cs`](src/DesignPatterns/Behavioral/TemplateMethod/Reports.cs)

---

## Çalıştırma

```bash
dotnet test
```

## İlgili projeler

- [OrderingService](https://github.com/ekremozenn/OrderingService): bu desenlerin DDD + CQRS ile gerçek bir serviste kullanımı
- [AspNetCore.Idempotency](https://github.com/ekremozenn/AspNetCore.Idempotency): middleware (Chain of Responsibility) ve Strategy ile değiştirilebilir depo

## Lisans

[MIT](LICENSE)
