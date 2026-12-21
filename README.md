# Live Quiz

İleri Programlama dersi kapsamında geliştirilen, yapay zekâ destekli canlı quiz uygulaması (Kahoot benzeri).

**Projenin Amacı:**
- Öğretmenlerin/kullanıcıların quiz ve sorular hazırlayabilmesi
- Canlı oturumlar (session) başlatıp öğrencilerin **kod** veya **QR kod** ile katılabilmesi
- İlerlemenin **manuel** (öğretmen kontrolünde) veya **zamanlı** (otomatik sayaç) olması
- Puanlamanın **statik** (sabit puan) veya **hıza bağlı** (hızlı cevaplayana daha çok puan) seçilebilmesi
- Belge yükleyip yapay zekâ (AI) ile otomatik soru üretilebilmesi
- Klasik (açık uçlu) soruların yapay zekâ tarafından otomatik kontrol edilip puanlanması
- Quiz sonunda soru istatistikleri ve katılımcı sıralaması (liderlik tablosu) gösterilmesi

---

## Proje Klasör Düzeni

```text
live_quiz/
├── backend/
│   ├── live_quiz.sln          # Çözüm (Solution) dosyası
│   ├── api/                   # Web API projesi (Backend kodları burada)
│   │   ├── Common/            # Herkesin kullanacağı ortak sınıflar (TemelEntity)
│   │   ├── Data/              # Veritabanı bağlantısı (AppDbContext)
│   │   ├── Features/          # TÜM ÖZELLİKLER BURADA (Herkes kendi klasöründe çalışır)
│   │   │   └── Kullanici/     # Örnek ve çalışan kullanıcı kayıt özelliği
│   │   └── Migrations/        # Veritabanı şema geçmişi
│   └── tests/                 # Birim testler (api ile birebir aynı klasör yapısında)
│
├── frontend/                  # React + TypeScript + Tailwind (Kullanıcı arayüzü)
│   └── src/
│       ├── app/               # Sayfa yönlendirmeleri (Router)
│       ├── shared/            # Ortak kodlar (API istemcisi vb.)
│       └── features/          # Ekranlar (Örn: features/kullanici/KayitSayfasi.tsx)
│
├── docs/                      # Görev rehberleri ve mimari dokümanlar
├── docker-compose.yml         # PostgreSQL veritabanı kurulumu
└── CONTRIBUTING.md            # Git kuralları ve adım adım görev yapma rehberi
```

---

## İlk Kurulum (Adım Adım Çalıştırma)

### Gereksinimler
1. **.NET SDK 9** yüklü olmalı ([İndir](https://dotnet.microsoft.com/download/dotnet/9.0))
2. **Node.js (v20 veya üzeri)** yüklü olmalı ([İndir](https://nodejs.org/))
3. **Docker Desktop** (açık ve çalışır durumda olmalı)
4. Terminalde `dotnet-ef` aracı kurulu olmalı:
   ```powershell
   dotnet tool install --global dotnet-ef
   ```

### 1. Veritabanını Başlatın
Terminali proje kök dizininde (`live_quiz`) açın:
```powershell
docker compose up -d
```
*(PostgreSQL arka planda `5432` portunda çalışacaktır).*

### 2. Veritabanı Tablolarını Oluşturun
```powershell
dotnet ef database update --project backend/api
```

### 3. Backend (API)'yi Çalıştırın
```powershell
dotnet run --project backend/api --launch-profile http
```
Tarayıcınızda açın: **[http://localhost:5249/swagger](http://localhost:5249/swagger)** (API arayüzünü göreceksiniz).

### 4. Frontend (Arayüz)'ü Çalıştırın
Yeni bir terminal açın ve şu komutları girin:
```powershell
cd frontend
npm install
npm run dev
```
Tarayıcınızda açın: **[http://localhost:5173/kayit](http://localhost:5173/kayit)** (Kayıt olma ekranı hazır çalışır durumdadır).
Telefonla QR üzerinden katılım için telefon ve bilgisayar aynı Wi-Fi ağına bağlı olmalıdır. QR kod yerel ağ adresini otomatik kullanır; Windows Güvenlik Duvarı erişim izni isterse Vite/Node.js için izin verin.

### 5. Testleri Çalıştırın
```powershell
dotnet test backend/live_quiz.sln
```
*(Tüm testlerin yeşil geçtiğini görmelisiniz).*

---

## Önemli Dokümanlar ve Başlangıç Kılavuzları
- 📌 **Nasıl kod yazacağım ve PR açacağım?** -> **[CONTRIBUTING.md](CONTRIBUTING.md)** dosyasını okuyun.
- 📌 **Proje Mimarisi ve İpuçları:** -> **[docs/mimari.md](docs/mimari.md)**
- 📌 **1. Hafta Görev Şablonu (Adım Adım):** -> **[docs/hafta1/GOREV_SABLONU.md](docs/hafta1/GOREV_SABLONU.md)**
- 📌 **Öğrenci Görev Listesi:** -> **[docs/hafta1/gorev-dagilimi.md](docs/hafta1/gorev-dagilimi.md)**
