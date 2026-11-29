# YMH219 - İstemci-Sunucu Chat Uygulaması

TCP/IP üzerinden çalışan, Windows Forms ile geliştirilmiş basit bir sohbet uygulamasıdır. Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevidir.

## Kullanılan Teknolojiler
- C# / .NET 10
- Windows Forms
- TcpListener, TcpClient, NetworkStream
- StreamReader / StreamWriter
- async / await
- Harici NuGet paketi kullanılmamıştır.

## Proje Yapısı
| Proje | Açıklama |
|-------|----------|
| `ChatServer` | İstemcileri kabul eden, bağlı istemcileri listeleyen ve mesajları herkese dağıtan sunucu |
| `ChatClient` | Kullanıcı adıyla sunucuya bağlanan ve mesajlaşan istemci |

## Sınıf Yapısı
| Sınıf | Görevi |
|-------|--------|
| `ClientInfo` (Sunucu) | Bağlı istemcinin kullanıcı adı, adresi, bağlanma zamanı ve akışları |
| `ChatConnection` (İstemci) | Sunucuya bağlanma, mesaj gönderme/alma ve bağlantıyı kesme |
| `Form1` (Sunucu) | Sunucuyu başlatma/durdurma, istemci listesi, kayıtlar |
| `Form1` (İstemci) | Bağlanma, mesajlaşma ekranı ve bağlantı durumu |

## Kurulum ve Çalıştırma
1. Depoyu klonlayın:
   `git clone https://github.com/KULLANICI_ADIN/YMH219-ChatApp.git`
2. `ChatApp.sln` dosyasını Visual Studio ile açın.
3. Çözüme sağ tık → **Başlangıç Projelerini Yapılandır** → **Birden çok başlangıç projesi** → ChatServer ve ChatClient'ı **Başlat** yapın.
4. **F5** ile çalıştırın. Sunucuda **Sunucuyu Başlat** butonuna basın.
5. İstemcide kullanıcı adı girip **Bağlan** butonuna basın.
6. Ek istemci için: ChatClient projesine sağ tık → **Hata Ayıkla → Yeni Örnek Başlat**.

**Aynı yerel ağda kullanım:** Sunucu bilgisayarın IP adresini `ipconfig` komutuyla öğrenin ve istemcide `127.0.0.1` yerine bu adresi yazın.

## Özellikler
- Kullanıcı adı ile bağlanma
- Birden fazla istemcinin aynı sohbet odasına katılması
- Mesajların saat bilgisiyle gösterilmesi
- Bağlan, Mesaj Gönder (buton veya Enter), Bağlantıyı Kes işlevleri
- Sunucuda bağlı istemcilerin kullanıcı adı, IP:port ve bağlanma saati ile listelenmesi
- Sunucuda olay kayıtları (bağlanma, ayrılma, mesajlar)
- Katılma/ayrılma bildirimleri
- Bağlantı hatalarında uygulama kapanmadan kullanıcıya mesaj gösterilmesi

## Ekran Görüntüleri
![Sunucu](screenshots/sunucu.png)
![İstemciler](screenshots/istemci.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Özel mesaj ve mesaj geçmişini dosyaya kaydetme henüz eklenmemiştir.
- Aynı kullanıcı adıyla birden fazla istemci bağlanabilir.
- Mesajlar şifrelenmeden gönderilir (yalnızca yerel ağ için tasarlanmıştır).

## Öğrenci
- **Ad Soyad:** Mehmet Boztepe
- **Öğrenci No:** 240541084