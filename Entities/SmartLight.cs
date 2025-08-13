// Gerekli namespace'leri içeri aktarıyoruz
using GitProje.Contrats; // ISchedulable arayüzü

namespace GitProje.Entities
{
    // SmartLight sınıfı, SmartDevice sınıfından türetilir ve ISchedulable arayüzünü uygular
    public class SmartLight : SmartDevice, ISchedulable
    {
        // Parlaklık değeri (0-100 arası)
        public int Brightness { get; private set; }

        // Yapıcı metot: Cihaz adı alınır ve varsayılan parlaklık 50 olarak ayarlanır
        public SmartLight(string name) : base(name)
        {
            Brightness = 50;
        }

        // Cihazı açma işlemi
        public override void TurnOn()
        {
            if (!IsOn)
            {
                IsOn = true;
                Log($"{Name} isimli cihaz açıldı."); // Cihaz yeni açıldı
            }
            else
            {
                Log($"{Name} isimli cihaz zaten açık."); // Zaten açıksa uyarı
            }
        }

        // Cihazı kapatma işlemi
        public override void TurnOff()
        {
            if (IsOn)
            {
                IsOn = false;
                Log($"{Name} isimli cihaz kapatıldı."); // Cihaz yeni kapatıldı
            }
            else
            {
                Log($"{Name} isimli cihaz zaten kapalı."); // Zaten kapalıysa uyarı
            }
        }


        // ISchedulable arayüzünden gelen görev zamanlama metodu
        public void ScheduleTask(DateTime dateTime, string task)
        {
            Console.WriteLine($"{Name} cihazı için '{task}' görevi {dateTime} zamanına planlandı.");
        }

        // Parlaklık ayarlama metodu
        public void SetBrightness(int level)
        {
            // Geçersiz değer kontrolü
            if (level < 0 || level > 100)
            {
                Console.WriteLine("Parlaklık 0 - 100 arasında olmalıdır.");
                return;
            }

            // Parlaklık güncellenir ve bilgi mesajı yazdırılır
            Brightness = level;
            Log($"Parlaklık {Brightness} olarak ayarlandı.");
        }
    }
}