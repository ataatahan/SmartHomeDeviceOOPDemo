namespace GitProje.Contrats
{
    // 1 - Tüm cihazların ortak davranışlarını tanımlayan arayüz
    public interface IDevice
    {
        // Cihazı açma işlemi
        void TurnOn();

        // Cihazı kapatma işlemi
        void TurnOff();

        // Cihazın mevcut durumunu (açık/kapalı) gösterme işlemi
        void ShowStatus();
    }
}