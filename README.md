# YMH219-ChatApp (İstemci-Sunucu TCP Chat Uygulaması)

**Öğrenci Adı Soyadı:** Helin Özmen
**Öğrenci Numarası:** 260541120

## Proje Amacı
Nesne Tabanlı Programlama (YMH 219) dersi kapsamında geliştirilen bu masaüstü uygulamasında; TCP/IP protokolü üzerinden istemci-sunucu mimarisiyle anlık mesajlaşma, asenkron veri okuma (`async/await`) ve nesne tabanlı mesaj modelleme (`ChatMesaji` sınıfı) uygulanmıştır.

## Kullanılan Teknolojiler
* C# / .NET Windows Forms
* `System.Net.Sockets` (`TcpListener`, `TcpClient`)
* `System.IO` (`StreamReader`, `StreamWriter`)
* Asenkron Programlama (`async` / `await`)
* Nesne Tabanlı Programlama (`ChatMesaji` sınıfı)

## Kurulum ve Çalıştırma Adımları
1. Bu depoyu bilgisayarınıza klonlayın veya ZIP olarak indirin.
2. `YMH219-ChatApp.slnx` (veya `.sln`) dosyasını Visual Studio ile açın ve `F5` ile çalıştırın.
3. İlk açılan pencerede **Sunucu Başlat** butonuna tıklayın.
4. Proje çıktısı içerisindeki (`bin/Debug/.../YMH219-ChatApp.exe`) çalıştırılabilir dosyayı ikinci kez açın, kullanıcı adınızı girin ve **Bağlan** butonuna basarak mesajlaşmayı başlatın.

## Temel Özellikler
* **Sunucu ve İstemci Modu:** Tek uygulama üzerinden hem sunucu başlatabilme hem de istemci olarak bağlanabilme.
* **Kullanıcı Adı ve Bağlantı Takibi:** Sunucu tarafında bağlanan istemcinin kullanıcı adı ve IP/Port bilgisini listeleme.
* **Zaman Damgalı Mesajlaşma:** Gönderilen ve alınan tüm mesajları `ChatMesaji` nesnesi aracılığıyla saat bilgisiyle biçimlendirerek görüntüleme.
* **Arayüz Donmadan İletişim:** `async/await` yapısı ile mesaj dinleme sırasında kullanıcı arayüzünün kilitlenmesini önleme.
* **Hata Yönetimi ve Bağlantı Kesme:** Bağlantı kopmalarında veya hatalı IP/Port girişlerinde uygulamanın çökmesini engelleyen `try-catch` blokları ve güvenli bağlantı sonlandırma.

## Ekran Görüntüleri
<img width="1821" height="907" alt="image" src="https://github.com/user-attachments/assets/25af5b39-6fcf-48cd-bdaa-049c34eb01d5" />


## Bilinen Sınırlamalar / Geliştirme Notları
* Uygulama şu an birebir (1 sunucu - 1 istemci) yerel ağ veya `127.0.0.1` (localhost) üzerinden mesajlaşmayı desteklemektedir; ilerleyen sürümlerde çoklu oda desteği ve mesaj geçmişini `.txt` dosyasına kaydetme özelliği eklenebilir.
