🏠 **Akıllı Cihaz Yönetim Sistemi**

---

📌 **Proje Hakkında**  
Bu proje, temel akıllı ev cihazlarının kontrolünü sağlayan konsol tabanlı bir C# uygulamasıdır.  
Işıklar, termostatlar ve güvenlik kameraları gibi cihazlar nesne yönelimli yapılarla modellenmiştir.  
Her cihaz kendi özelliklerine sahiptir ve ortak davranışlar arayüzler ve soyut sınıflar aracılığıyla paylaşılır.

---

🎯 **Özellikler**

✅ Cihaz açma/kapatma  
💡 Parlaklık ayarı (SmartLight)  
🌡️ Sıcaklık ayarı (SmartThermostat)  
📹 Kayıt başlat/durdur (SecurityCamera)  
📶 Ağ bağlantısı (Wi-Fi)  
🕒 Görev zamanlama  
📋 Cihaz durumunu görüntüleme  
🖨️ Renkli log sistemi ile bilgi takibi

---

🛠️ **Kullanılan Teknolojiler**

- C# programlama dili  
- Konsol uygulaması  
- Nesne yönelimli programlama (OOP)  
- Arayüz kullanımı  
- Soyut sınıf yapısı  
- Basit istisna ve durum kontrolü

---

📁 **Proje Yapısı**

| Klasör / Sınıf                  | Açıklama                                      |
|--------------------------------|-----------------------------------------------|
| `Contrats`                     | Arayüzler (`IDevice`, `IConnectable`, `ISchedulable`) |
| `Entities`                     | Cihaz sınıfları (`SmartLight`, `SmartThermostat`, `SecurityCamera`) |
| `SmartDevice`                  | Tüm cihazların temel soyut sınıfı             |
| `Program.cs` (isteğe bağlı)    | Uygulama giriş noktası                        |

---

▶️ **Kullanım**

Program çalıştırıldığında kullanıcıya cihaz bazlı bir menü sunulur.  
Menü üzerinden aşağıdaki işlemler yapılabilir:

- Cihazı aç/kapat  
- Durumunu görüntüle  
- Parlaklık veya sıcaklık ayarı yap  
- Kayıt başlat/durdur  
- Görev zamanla  
- Ağ bağlantısı kur

Her işlem sonrası kullanıcıya bilgi verilir ve loglama yapılır.

---

🤝 **Katkıda Bulunma**

Projeye katkıda bulunmak, hata bildirmek veya yeni özellik önermek istersen iletişime geçmen yeterli.  
Pull request gönderebilir veya issue açabilirsin.

---

🙏 **Teşekkürler!**  
Bu projeyi inceleyip kullandığın için teşekkürler.  
Umarım hem öğrenir hem geliştirirsin!
