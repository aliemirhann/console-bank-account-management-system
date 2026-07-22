# Console Bank Account Management System

.NET 8 ve C# kullanılarak geliştirilmiş, konsol tabanlı bir banka hesap yönetim sistemidir.

## Projenin Amacı

Bu proje; banka hesaplarının oluşturulması, listelenmesi, yönetilmesi ve hesaplar üzerinde finansal işlemlerin güvenli biçimde gerçekleştirilmesi amacıyla geliştirilmiştir.

Uygulama; nesne yönelimli programlama, koleksiyonlar, LINQ, hata yönetimi ve katmanlara ayrılmış proje yapısı gibi temel yazılım geliştirme kavramlarının uygulanmasını amaçlamaktadır.

## Özellikler

- Checking ve Savings türlerinde hesap oluşturma
- Benzersiz hesap numarası üretme
- Bütün hesapları listeleme
- Hesap numarasına göre hesap bulma
- Hesaba para yatırma
- Hesaptan para çekme
- Hesaplar arasında para transferi
- İşlem geçmişini görüntüleme
- İşlem türüne ve tarih aralığına göre filtreleme
- Hesap türüne ve hesap durumuna göre filtreleme
- Bakiyesi sıfır olan hesabı kapatma
- Banka istatistiklerini görüntüleme
- Güvenli kullanıcı girdisi ve hata yönetimi

## İş Kuralları

- Yeni hesaplar sıfır bakiye ile oluşturulur.
- İşlem miktarı sıfırdan büyük olmalıdır.
- Hesap bakiyesinden daha fazla para çekilemez.
- Kaynak ve hedef hesap aynı olamaz.
- Kapalı hesaplarda para yatırma, para çekme ve transfer işlemi yapılamaz.
- Bakiyesi sıfır olmayan hesap kapatılamaz.
- Başarılı finansal işlemler işlem geçmişine kaydedilir.
- Transfer işlemi kaynak hesap için `TransferOut`, hedef hesap için `TransferIn` olarak kaydedilir.

## Kullanılan Teknolojiler ve Teknikler

- .NET 8
- C#
- Console Application
- Object-Oriented Programming
- Encapsulation
- Abstraction
- Interface
- Enum
- Nullable types
- `DateTime`
- `List<T>`
- `Dictionary<TKey, TValue>`
- LINQ
- Exception handling
- Custom exception
- Extension method
- Static class
- StringBuilder
- Object initializer
- Git ve GitHub

## Proje Yapısı

```text
Enums/          Hesap ve işlem türleri
Exceptions/     Özel hata sınıfları
Extensions/     Hesap görüntüleme extension metodu
Helpers/        Konsol girdisi ve hesap numarası yardımcıları
Interfaces/     Banka servisinin sözleşmesi
Models/         Hesap, işlem ve istatistik modelleri
Services/       İş kuralları ve banka işlemleri
UI/             Konsol menüsü ve kullanıcı etkileşimi
Program.cs      Uygulamanın başlangıç noktası
```

## Gereksinimler

Projeyi çalıştırmak için bilgisayarda .NET 8 SDK kurulu olmalıdır.

Kurulu .NET sürümlerini kontrol etmek için:

```bash
dotnet --list-sdks
```

## Kurulum ve Çalıştırma

Projeyi GitHub'dan klonlayın:

```bash
git clone https://github.com/aliemirhann/console-bank-account-management-system.git
```

Proje klasörüne geçin:

```bash
cd console-bank-account-management-system
```

Projeyi derleyin:

```bash
dotnet build
```

Uygulamayı çalıştırın:

```bash
dotnet run
```

## Menü

```text
1  - Hesap Aç
2  - Hesapları Listele
3  - Para Yatır
4  - Para Çek
5  - Transfer Yap
6  - İşlem Geçmişini Görüntüle
7  - Hesap Kapat
8  - İşlemleri Filtrele
9  - İstatistikleri Görüntüle
10 - Çıkış
```

## Örnek Kullanım Akışı

1. Bir Checking hesabı oluşturulur.
2. Bir Savings hesabı oluşturulur.
3. Checking hesabına para yatırılır.
4. Checking hesabından Savings hesabına transfer yapılır.
5. İşlem geçmişi ve banka istatistikleri görüntülenir.
6. Bakiyesi sıfır olan hesap güvenli biçimde kapatılır.

## Hata Yönetimi

Uygulama geçersiz kullanıcı girdilerinde kapanmaz ve kullanıcıdan tekrar giriş ister.

Yetersiz bakiye durumunda özel `InsufficientBalanceException` sınıfı kullanılır. Kapalı hesap, geçersiz miktar, bulunamayan hesap ve geçersiz tarih aralığı gibi durumlar uygun exception türleriyle yönetilir.

## Bilinen Sınırlamalar

- Veriler yalnızca bellekte tutulur.
- Uygulama kapatıldığında oluşturulan hesaplar ve işlemler kaybolur.
- Veritabanı kullanılmamaktadır.
- Kullanıcı girişi ve yetkilendirme bulunmamaktadır.
- Hesap numarası sayacı uygulama yeniden başlatıldığında sıfırlanır.
- Uygulama eş zamanlı kullanıcı işlemlerini desteklemez.