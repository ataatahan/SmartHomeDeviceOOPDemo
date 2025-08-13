// Gerekli arayüzleri içeri aktarıyoruz
using GitProje.Contrats;

namespace GitProje.Entities
{
    // SmartThermostat sınıfı, SmartDevice sınıfından türetilir
    // IConnectable ve ISchedulable arayüzlerini uygular
    public class SmartThermostat : SmartDevice, IConnectable, ISchedulable
    {
        // Termostatın sıcaklık değeri
        public int Temperature { get; private set; }

        // Yapıcı metot: Cihaz adı alınır ve varsayılan sıcaklık 20°C olarak ayarlanır
        public SmartThermostat(string name) : base(name)
        {
            Temperature = 20;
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

        // IConnectable arayüzünden gelen ağ bağlantısı metodu
        public void ConnectToNetwork(string ssid, string password)
        {
            // Basit şifre kontrolü (örnek amaçlı)
            if (password == "123")
                Console.WriteLine($"{ssid} Network ağına bağlandı.");
            else
                Console.WriteLine($"{ssid} Ağına Bağlanılamadı. Şifre hatalı.");
        }

        // ISchedulable arayüzünden gelen görev zamanlama metodu
        public void ScheduleTask(DateTime dateTime, string task)
        {
            Console.WriteLine($"{Name} cihazı için '{task}' görevi {dateTime} zamanına planlandı.");
        }

        // Sıcaklık ayarlama metodu
        public void SetTemperature(double value)
        {
            // Geçersiz değer kontrolü
            if (value < 10 || value > 35)
            {
                Console.WriteLine("Sıcaklık 10 - 35 arasında olmalıdır.");
                return;
            }

            // Sıcaklık güncellenir ve bilgi mesajı yazdırılır
            Temperature = (int)value;
            Log($"Sıcaklık {Temperature} olarak ayarlandı.");
        }
    }
}
