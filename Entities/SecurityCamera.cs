// Gerekli arayüzü içeri aktarıyoruz
using GitProje.Contrats;

namespace GitProje.Entities
{
    // SecurityCamera sınıfı, SmartDevice sınıfından türetilir ve IConnectable arayüzünü uygular
    public class SecurityCamera : SmartDevice, IConnectable
    {
        // Kameranın kayıt yapıp yapmadığını belirten özellik
        public bool IsRecording { get; private set; }

        // Yapıcı metot - cihaz adı alınır ve varsayılan olarak kayıt kapalı başlatılır
        public SecurityCamera(string name) : base(name)
        {
            IsRecording = false;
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

        // Kayıt durdurma metodu
        public void StopRecording()
        {
            if (IsRecording)
            {
                IsRecording = false;
                Log($"Kayıt durduruldu: {DateTime.Now}");
            }
            else
            {
                Log("Kayıt zaten durdurulmuş durumda.");
            }
        }

        // Kayıt başlatma metodu
        public void StartRecording()
        {
            if (!IsRecording)
            {
                IsRecording = true;
                Log($"Kayıt Başladı: {DateTime.Now}");
            }
        }
    }
}