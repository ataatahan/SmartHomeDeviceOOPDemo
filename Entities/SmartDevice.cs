// Gerekli arayüzü içeri aktarıyoruz
using GitProje.Contrats;

namespace GitProje.Entities
{
    // Tüm akıllı cihazlar için temel soyut sınıf
    public abstract class SmartDevice : IDevice
    {
        // Cihazın adı
        public string Name { get; set; }

        // Cihazın açık/kapalı durumu
        public bool IsOn { get; protected set; }

        // Cihazı kapatma işlemi - alt sınıflar tarafından uygulanmalı
        public abstract void TurnOff();

        // Cihazı açma işlemi - alt sınıflar tarafından uygulanmalı
        public abstract void TurnOn();

        // Yapıcı metot - cihaz adı alınır ve varsayılan olarak kapalı başlatılır
        protected SmartDevice(string name)
        {
            Name = name;
            IsOn = false;
        }

        // Cihazın mevcut durumunu ekrana yazdırır
        public void ShowStatus()
        {
            Console.WriteLine($"{Name} durumu: {(IsOn ? "Açık" : "Kapalı")}");
        }

        // Loglama işlemi - mesajı zaman damgası ve yeşil renkle gösterir
        protected void Log(string message)
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"\t{DateTime.Now} - {Name} : {message}");
            Console.ResetColor();
        }
    }
}