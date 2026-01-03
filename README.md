# ECommerceApp

Basit bir ASP.NET Core MVC e-ticaret örnek uygulaması.

Ön gereksinimler
- .NET 8 SDK

Çalıştırma
1. Proje köküne gidin:
```powershell
cd "C:\Users\ERDEM\Desktop\e ticaret ödev"
```
2. Uygulamayı çalıştırın:
```powershell
dotnet run --project "ECommerceApp"
```

Notlar
- Geliştirme ayarları (`appsettings.Development.json`) `.gitignore` içinde korunuyor; gizli bilgiler varsa bunları paylaşmayın.
- Eğer HTTPS sertifika uyarısı alırsanız, yerel geliştirici sertifikasını güvenmek için:
```powershell
dotnet dev-certs https --trust
```
