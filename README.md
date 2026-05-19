# 💧 Su Sipariş Sistemi

C# 7.3 + Windows Forms ile geliştirilmiş basit su sipariş telefon uygulaması.

---

## 📁 Proje Yapısı

```
SuSiparis/
├── SuSiparis.csproj          # Proje dosyası (.NET 4.7.2 / WinForms)
├── Program.cs                # Giriş noktası
├── App.config                # SQLite provider config
│
├── Models/
│   ├── Customer.cs           # Müşteri modeli
│   └── Order.cs              # Sipariş modeli
│
├── Data/
│   └── DatabaseManager.cs    # SQLite CRUD işlemleri
│
├── Services/
│   ├── SipService.cs         # SIPSorcery ile gelen çağrı algılama
│   └── SipSettings.cs        # SIP bağlantı ayarları
│
├── Forms/
│   ├── MainForm.cs           # Ana ekran
│   ├── NewCustomerForm.cs    # Yeni müşteri / düzenleme formu
│   ├── SimulateCallDialog.cs # Test çağrısı simülasyonu
│   ├── OrderHistoryForm.cs   # Müşteri sipariş geçmişi
│   ├── AllOrdersForm.cs      # Tüm siparişler listesi
│   ├── AllCustomersForm.cs   # Tüm müşteriler listesi
│   └── SettingsForm.cs       # SIP sunucu ayarları
│
└── Properties/
    └── AssemblyInfo.cs
```

---

## 🚀 Kurulum & Derleme

### Gereksinimler
- Windows 10/11
- Visual Studio 2019+ veya .NET SDK 4.7.2+
- NuGet paketleri (otomatik yüklenir):
  - `System.Data.SQLite` 1.0.118
  - `SIPSorcery` 6.0.8

### Derleme Adımları

```bash
# Visual Studio ile:
# 1. SuSiparis.csproj dosyasını aç
# 2. NuGet paketlerini geri yükle (Restore)
# 3. Build → Build Solution (F6)
# 4. Debug → Start (F5)

# Komut satırı ile:
cd SuSiparis
dotnet restore
dotnet build
dotnet run
```

---

## 🖥️ Kullanım

### Ana Ekran Bölümleri

| Bölüm | Açıklama |
|-------|----------|
| **Üst Çubuk** | Uygulama adı, SIP bağlantı durumu, menü butonları |
| **Çağrı Paneli** | Gelen çağrı bilgisi ve arayan numara |
| **Müşteri Paneli** | Kayıtlı müşteri bilgileri (ad, adres, son sipariş, not) |
| **Sipariş Paneli** | 1 / 2 Damacana hızlı sipariş butonları |

### Akış

```
Telefon Çalar
     │
     ▼
Numara Algılanır
     │
     ├─── Kayıtlı Müşteri ──► Müşteri bilgileri ekranda gösterilir
     │                              │
     │                              ▼
     │                        1 veya 2 Damacana butonu
     │                              │
     │                              ▼
     │                        Sipariş SQLite'a kaydedilir
     │
     └─── Yeni Numara ──────► "Yeni Müşteri" formu açılır
                                    │
                                    ▼
                              Ad, Telefon, Adres, Not girilir
                                    │
                                    ▼
                              Kaydet → Müşteri oluşturulur
                                    │
                                    ▼
                              Sipariş verilebilir
```

### Test Çağrısı (SIP Donanımı Olmadan)
Ana ekranda **"📲 Test Çağrısı"** butonuna tıklayın, telefon numarası girin.

---

## ⚙️ SIP Ayarları

**Ayarlar** butonundan SIP sunucu bilgilerini girin:

| Alan | Açıklama |
|------|----------|
| Sunucu | SIP sunucu IP veya hostname |
| Port | Varsayılan: 5060 |
| Kullanıcı | SIP kullanıcı adı |
| Şifre | SIP şifresi |
| Domain | SIP domain |

> **Not:** SIP bağlantısı olmadan uygulama "Test Çağrısı" butonu ile çalışmaya devam eder.

---

## 🗄️ Veritabanı

SQLite veritabanı (`susiparis.db`) uygulama klasöründe otomatik oluşturulur.

### Tablolar

**Customers**
| Kolon | Tip | Açıklama |
|-------|-----|----------|
| Id | INTEGER PK | Otomatik artan |
| FullName | TEXT | Ad Soyad |
| Phone | TEXT UNIQUE | Telefon numarası |
| Address | TEXT | Adres |
| Note | TEXT | Not |

**Orders**
| Kolon | Tip | Açıklama |
|-------|-----|----------|
| Id | INTEGER PK | Otomatik artan |
| CustomerId | INTEGER FK | Müşteri referansı |
| Quantity | INTEGER | Damacana adedi |
| OrderDate | TEXT | Sipariş tarihi (ISO 8601) |

---

## 📦 NuGet Paketleri

```xml
<PackageReference Include="System.Data.SQLite" Version="1.0.118" />
<PackageReference Include="SIPSorcery" Version="6.0.8" />
```

---

## 🔧 Geliştirme Notları

- **C# 7.3** dil sürümü kullanılmıştır (nullable disable)
- **Windows Forms** ile tamamen kod tabanlı UI (designer dosyası yok)
- SIP katmanı `SIPSorcery` kütüphanesi üzerinden çalışır
- SIP bağlantısı başarısız olsa bile uygulama çalışmaya devam eder
- Tüm UI thread-safe `Invoke` ile güncellenir
