# Katkı ve Git Çalışma Rehberi (Öğrenciler İçin)

Bu proje sınıfça ortak geliştirildiği için herkesin aynı kurallara uyması, kodların birbirini ezmemesi için çok önemlidir. Lütfen görevinize başlamadan önce burayı dikkatlice okuyun.

---

## 🌳 1. Git Dalları (Branch Yapısı) Nasıl Çalışır?

Projemizde iki ana dal vardır:

1. **`main` (Ana Sürüm):**
   - Sadece test edilmiş, sorunsuz çalışan ve hocanın/sorumlunun onayladığı sürümler burada durur.
   - **Kimse doğrudan `main` dalına kod göndermez (push yapmaz)!**
2. **`dev` (Geliştirme Dalı):**
   - Tüm öğrencilerin birleşme noktasıdır.
   - Yeni bir göreve başlarken **her zaman `dev` dalından** dal açacaksınız.
   - İşiniz bittiğinde Pull Request (PR)'ınızı **`dev` dalına** göndereceksiniz.

---

## 🚀 2. Bir Göreve Başlarken Adım Adım Ne Yapacaksınız?

### Adım 1: En güncel geliştirme kodunu alın
Bilgisayarınızda terminali açın:
```bash
git checkout dev
git pull origin dev
```

### Adım 2: Kendi göreviniz için yeni bir dal açın
Dal ismini görevinize göre sade ve anlaşılır seçin:
```bash
# Örnek: Quiz tablosunu yapacaksanız:
git checkout -b ozellik/quiz-tablosu

# Veya sorumlu kişi numarasıyla:
git checkout -b kisi-1-quiz-tablosu
```

### Adım 3: Kodunuzu yazın ve test edin
- Kodunuzu `backend/api/Features/<TabloAdi>/` altına yazın.
- Testinizi `backend/tests/Features/<TabloAdi>/` altına yazın.
- Kodun çalıştığından emin olmak için test komutunu çalıştırın:
  ```bash
  dotnet test backend/live_quiz.sln
  ```
  *(Tüm testlerin "Passed" olduğunu görün).*

### Adım 4: Değişikliklerinizi commit edin (kaydedin)
```bash
git status                     # Hangi dosyaları değiştirdiğinizi görün
git add .                      # Değişiklikleri hazırlayın
git commit -m "feat: quiz tablosu ve ekle-listele endpointi"
```

### Adım 5: GitHub'a gönderin (push)
```bash
git push -u origin ozellik/quiz-tablosu
```

### Adım 6: GitHub'da Pull Request (PR) Açın
1. Projenin GitHub sayfasına gidin.
2. **"Compare & pull request"** butonuna tıklayın.
3. ⚠️ **EN ÖNEMLİ KISIM:** Hedef dal (base) olarak **`dev`** seçili olmalıdır! (Base: `dev` <- Compare: `ozellik/quiz-tablosu`).
4. Ne yaptığınızı kısaca yazın ve en az 1 arkadaşınızdan inceleyip onaylamasını rica edin.

---

## 🗄️ 3. Veritabanı Migration Kuralları (Önemli!)

Yeni bir tablo eklediğinizde veritabanına bildirmek için "migration" oluşturmanız gerekir:

```bash
dotnet ef migrations add <TabloAdi>Ekledim --project backend/api
dotnet ef database update --project backend/api
```

### Eğer başka biri de migration eklediyse ve çakışma olursa:
1. Korkmayın! `dev` dalındaki değişiklikleri kendi dalınıza çekin:
   ```bash
   git pull origin dev
   ```
2. Kendi oluşturduğunuz son migration dosyasını silip yeniden oluşturun:
   ```bash
   dotnet ef migrations remove --project backend/api
   dotnet ef migrations add <TabloAdi>Ekledim --project backend/api
   ```
3. `AppDbContextModelSnapshot.cs` dosyasını asla elle düzenlemeyin; Entity Framework yukarıdaki komutla onu otomatik düzeltecektir.

---

## 💡 4. Altın Kurallar
1. **Şifre veya gizli anahtarları GitHub'a göndermeyin.** Kendi ayarlarınız için `appsettings.Local.json` kullanabilirsiniz (bu dosya git tarafından yok sayılır).
2. **Birim testi yazmadan PR açmayın.** Herkesin yazdığı endpoint için en az 1-2 basit test yazması zorunludur (örnek için `backend/tests/Features/Kullanici/` klasörüne bakın).
3. **Takıldığınız yerde sorun.** Takım arkadaşlarınıza ya da hocanıza sormaktan çekinmeyin.
