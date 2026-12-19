# YMH219-Chatbot

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi: bir **büyük dil modeline (LLM)** bağlanıp kullanıcıyla sohbet eden **sohbet botu** uygulaması (C# / Windows Forms).

Uygulama `HttpClient` ile LLM servisine **asenkron** (`async/await`) **POST** isteği gönderir; isteğin gövdesini ve servisten gelen cevabı **JSON** olarak `System.Text.Json` ile hazırlar/çözümler. **Konuşma geçmişi** bir koleksiyonda (`List<Mesaj>`) tutulur ve her istekte bağlam olarak modele gönderilir; böylece bot önceki mesajları hatırlar. Tüm sohbet mantığı `ChatServisi` sınıfında kapsüllenmiştir; servise ulaşılamadığında uygulama çökmez, anlaşılır bir mesaj gösterir.

## Model / Servis Tercihi

Varsayılan olarak **Ollama** ile **bilgisayarda yerel çalışan** bir model kullanılır — **ücretsizdir, API anahtarı gerekmez** ve internet olmadan da çalışır. Ekran görüntüleri `qwen2.5:1.5b` modeliyle alınmıştır.

```
POST http://localhost:11434/api/chat
{ "model": "qwen2.5:1.5b", "stream": true,
  "messages": [ { "role": "system", "content": "Sen yardımsever bir ..." },
                { "role": "user", "content": "Merhaba, adım Arda." },
                { "role": "assistant", "content": "Merhaba Arda! ..." },
                { "role": "user", "content": "Adımı hatırlıyor musun?" } ] }
```

Cevap, her satırı ayrı bir JSON olan bir akış (stream) olarak gelir; uygulama her parçayı geldiği anda ekrana yazar:

```json
{"message":{"role":"assistant","content":"Evet"},"done":false}
{"message":{"role":"assistant","content":", adın"},"done":false}
{"message":{"role":"assistant","content":""},"done":true}
```

İsteğe bağlı olarak **OpenAI uyumlu bir bulut API** (OpenAI, Groq, OpenRouter …) da kullanılabilir (`POST {ApiAdres}/chat/completions`). Bunun için ayar dosyasında `"Saglayici": "OpenAI"` yazılır ve API anahtarı verilir (aşağıya bakın).

## Kullanılan Teknolojiler / NuGet Paketleri

Ek NuGet paketi **kullanılmamıştır**; her şey .NET'in yerleşik kütüphaneleriyle yapılmıştır.

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 8 (`net8.0-windows`) | Uygulama |
| Windows Forms | Arayüz (RichTextBox, TextBox, ComboBox, MenuStrip, StatusStrip) |
| `System.Net.Http.HttpClient` (.NET yerleşik) | LLM servisine POST isteği, akışlı (stream) cevap okuma |
| `async` / `await`, `CancellationToken` | Arayüzü dondurmadan istek, **Durdur** ile iptal, zaman aşımı |
| `System.Text.Json` / `System.Net.Http.Json` (.NET yerleşik) | İstek gövdesini JSON'a çevirme, cevabı çözümleme, sohbeti JSON olarak kaydetme |
| `List<Mesaj>` koleksiyonu | Konuşma geçmişi ve bağlam yönetimi |
| [Ollama](https://ollama.com) | Yerel LLM sunucusu (ayrı kurulur) |

## Kurulum ve Çalıştırma

**1. Ollama'yı kurun ve bir model indirin** (yerel model için, bir kez yapılır)

```powershell
winget install Ollama.Ollama      # veya https://ollama.com/download
ollama pull qwen2.5:1.5b          # küçük ve hızlı (~1 GB); daha iyi Türkçe için: ollama pull llama3.2
```

Kurulumdan sonra Ollama arka planda çalışır (`http://localhost:11434`). Çalışmıyorsa `ollama serve` komutuyla başlatılabilir.

**2. Projeyi çalıştırın**

1. Depoyu klonlayın: `git clone https://github.com/ArdaYesil/YMH219-Chatbot.git`
2. `YMH219-Chatbot.sln` dosyasını Visual Studio 2022 (veya daha yeni) ile açın.
3. `F5` ile çalıştırın. Uygulama açılınca Ollama'daki modelleri listeler ve ilkini seçer.

Komut satırından: `dotnet run --project Chatbot`

**Gereksinimler:** Windows 10/11, .NET 8 SDK (veya daha yeni), Ollama (yerel model için) ya da bir bulut API anahtarı.

**İsteğe bağlı ayar dosyası (bulut API / farklı adres)** — API anahtarı **koda gömülmez**:

1. `Chatbot/ayarlar.ornek.json` dosyasını aynı klasöre `ayarlar.json` adıyla kopyalayın.
2. Bulut API için `"Saglayici": "OpenAI"`, `"ApiAdres"` ve `"ApiAnahtari"` değerlerini doldurun. İsterseniz anahtarı dosya yerine `CHATBOT_API_KEY` ortam değişkenine de yazabilirsiniz.

```json
{ "Saglayici": "OpenAI", "ApiAdres": "https://api.groq.com/openai/v1",
  "ApiAnahtari": "gsk_...", "Model": "llama-3.1-8b-instant" }
```

`ayarlar.json` **.gitignore** ile depo dışında tutulur; böylece API anahtarı GitHub'a yüklenmez. Dosya yoksa uygulama yerel Ollama ile çalışır.

## Temel Özellikler

**Sohbet**
- Mesaj yazıp **Gönder** düğmesi veya **Enter** ile gönderme (**Shift+Enter** yeni satır)
- Botun cevabı **parça parça (canlı)** ekrana yazılır; istek sürerken arayüz donmaz
- **Durdur** düğmesi / **Esc** ile cevap üretimini yarıda kesme (gelen kısım geçmişte kalır)
- Mesajlar renkli başlık ve saatle gösterilir (*Sen* mavi, *Bot* yeşil, uyarılar kırmızı)

**Konuşma geçmişi ve bağlam**
- Tüm mesajlar `ChatServisi` içindeki `List<Mesaj>` koleksiyonunda tutulur; her istekte **sistem talimatı + son 20 mesaj** bağlam olarak gönderilir (sınır `ayarlar.json` → `MaxBaglamMesaji`)
- Durum çubuğunda mesaj sayısı ve bağlamın yaklaşık token sayısı görünür
- Hata olursa kullanıcının mesajı geçmişten geri alınır ve mesaj kutusuna geri konur (bağlam tutarlı kalır, mesaj kaybolmaz)

**İsteğe bağlı geliştirmeler**
- **Bota rol / sistem talimatı verme:** hazır roller (*Genel asistan, Ders asistanı (NTP), C# kod yardımcısı, İngilizce pratik, Kısa cevap*) veya **Ctrl+T** ile özel talimat
- **Model seçme:** servisteki modeller açılır listede gelir (↻ / F5 ile yenilenir); listede olmayan bir model adı da yazılabilir
- **Geçmişi temizleme:** `/temizle` komutu, **Ctrl+L** veya *Sohbet → Geçmişi Temizle*
- **Sohbeti dosyaya kaydetme / okuma:** *Dosya → Sohbeti Kaydet (.json)* ve *Sohbet Aç*; okunabilir *.txt* olarak dışa aktarma. Ayrıca uygulama kapanırken son sohbet `%AppData%\YMH219-Chatbot\son_sohbet.json` dosyasına otomatik kaydedilir ve açılışta geri yüklenir
- **Son cevabı yeniden üretme** (**Ctrl+R** veya `/yeniden`)

**Komutlar** (mesaj kutusuna yazılır)

| Komut | İşlev |
|---|---|
| `/temizle` | Konuşma geçmişini temizler (yeni sohbet) |
| `/model <ad>` | Kullanılacak modeli değiştirir |
| `/rol <talimat>` | Bota yeni sistem talimatı verir |
| `/yeniden` | Son cevabı yeniden üretir |
| `/kaydet` | Sohbeti dosyaya kaydeder |
| `/yardim` | Komut listesini gösterir |

**Hata yönetimi** — hatalar `ChatException` ile türlerine ayrılır, sohbet alanında ve durum çubuğunda kırmızı olarak gösterilir; uygulama kapanmaz:

| Durum | Mesaj |
|---|---|
| Ollama çalışmıyor / adres yanlış / internet yok | *Servise bağlanılamadı* + Ollama'yı başlatma ipuçları |
| Seçilen model serviste yok (HTTP 404) | *Model bulunamadı* |
| API anahtarı eksik veya geçersiz (401/403) | *Yetkilendirme hatası* |
| İstek sınırı aşıldı (429) | *İstek sınırı aşıldı* |
| Servis belirtilen sürede cevap vermedi | *Zaman aşımı* |
| Boş/bozuk cevap, diğer HTTP hataları | *Beklenmeyen cevap* / *Servis hatası* (servisin mesajıyla) |
| Boş mesaj, model seçilmemiş | Gönder düğmesi pasif kalır |

## Proje Yapısı

```
Chatbot/
├── Program.cs                     Giriş noktası, beklenmeyen hata yakalayıcı
├── MainForm.cs / .Designer.cs     Sohbet penceresi (yalnızca ChatServisi'ni kullanır)
├── TalimatFormu.cs                Sistem talimatı düzenleme penceresi
├── ayarlar.ornek.json             Örnek ayar dosyası (asıl ayarlar.json depoya yüklenmez)
├── Models/
│   ├── Mesaj.cs                   Rol (sistem/kullanıcı/asistan) + içerik + zaman
│   ├── BotRolu.cs                 Hazır sistem talimatları
│   └── SohbetKaydi.cs             Dosyaya kaydedilen sohbet
└── Services/
    ├── ChatServisi.cs             Sohbet mantığı: geçmiş, bağlam, sistem talimatı
    ├── ILlmSaglayici.cs           LLM servisi arayüzü
    ├── LlmSaglayiciTemel.cs       Ortak kısım: HttpClient POST, stream okuma, zaman aşımı, hata çevirme
    ├── OllamaSaglayici.cs         Yerel Ollama (/api/chat, /api/tags)
    ├── OpenAiUyumluSaglayici.cs   Bulut API (/chat/completions, SSE)
    ├── ChatException.cs           Kullanıcıya gösterilecek, türlendirilmiş hata
    ├── Ayarlar.cs                 ayarlar.json okuma, sağlayıcı oluşturma (fabrika metodu)
    └── SohbetDosyaServisi.cs      Sohbeti JSON kaydet/aç, .txt dışa aktar
```

**Nesne tabanlı tasarım**
- **Kapsülleme:** Konuşma geçmişi `ChatServisi` içinde özel (`private`) bir listedir; dışarıya yalnızca `IReadOnlyList<Mesaj>` olarak açılır ve yalnızca servisin metotlarıyla (`GonderAsync`, `GecmisiTemizle`, `KayittanYukle`) değiştirilir. Form; HTTP, JSON ve bağlam ayrıntılarını bilmez.
- **Arayüz ve çok biçimlilik:** `ChatServisi` yalnızca `ILlmSaglayici` arayüzünü bilir. Ollama ve bulut API aynı arayüzü uygular; hangisinin kullanılacağına `Ayarlar.SaglayiciOlustur()` karar verir. Yeni bir servis eklemek için bu arayüzü uygulayan bir sınıf yazmak yeterlidir.
- **Kalıtım (şablon metot):** HTTP isteği, akış okuma, zaman aşımı ve hata çevirme `LlmSaglayiciTemel` soyut sınıfındadır; alt sınıflar yalnızca istek gövdesini ve cevap biçimini (`IstekGovdesiOlustur`, `SatirdanParcaAl`, `ModelListesiniCoz`) tanımlar.
- **Hata yönetimi:** Ağ, zaman aşımı, HTTP ve JSON hataları servis katmanında yakalanıp `ChatException`'a (türüyle birlikte) çevrilir; kullanıcı iptali (`OperationCanceledException`) hatadan ayrı tutulur.

## Ekran Görüntüleri

**Sohbet ve bağlam** — bot önceki mesajda söylenen adı hatırlıyor

![Sohbet](docs/01-sohbet.png)

**Bot rolü (sistem talimatı): İngilizce pratik** — bot verilen role uyarak dilbilgisi hatasını düzeltiyor

![Bot rolü](docs/02-bot-rolu.png)

**Servise ulaşılamadığında** — uygulama kapanmaz, anlaşılır mesaj ve çözüm önerisi gösterir

![Servis yok](docs/03-servis-yok.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Yerel modelin hızı ve cevap kalitesi bilgisayarın donanımına ve seçilen modele bağlıdır. Küçük modeller (`qwen2.5:1.5b`) hızlıdır ancak Türkçede zaman zaman hatalı/garip cümleler kurabilir; daha büyük modeller (`llama3.2`, `qwen2.5:7b`) daha iyi cevap verir ama daha yavaştır. İlk mesajda model belleğe yüklendiği için cevap gecikebilir; Ollama'nın ilk çalıştırılışında bu süre zaman aşımını (120 sn) geçebilir; bu durumda uygulama *Zaman aşımı* uyarısı verir ve mesaj tekrar gönderilebilir (süre `ayarlar.json` → `ZamanAsimiSaniye` ile artırılabilir).
- Bağlam son 20 mesajla sınırlıdır; daha eski mesajlar modele gönderilmez (çok uzun konuşmalarda bot en baştaki ayrıntıları unutabilir). Token sayısı yaklaşık (≈4 karakter/token) hesaplanır.
- Cevaplardaki Markdown (`**kalın**`, kod blokları) biçimlendirilmeden düz metin olarak gösterilir.
- Bulut API desteği OpenAI `chat/completions` biçimini kullanan servislerle sınırlıdır (OpenAI, Groq, OpenRouter …); farklı biçimli API'ler için yeni bir `ILlmSaglayici` sınıfı yazılmalıdır.
- Ayarlar (sağlayıcı, adres, anahtar) uygulama içinden değil `ayarlar.json` dosyasından değiştirilir; değişiklik için uygulama yeniden başlatılmalıdır.
- *Servis yok* ekran görüntüsü Ollama durdurularak alınmıştır.

## Öğrenci

- **Ad Soyad:** Arda Yeşil
- **Öğrenci No:** 250542013
