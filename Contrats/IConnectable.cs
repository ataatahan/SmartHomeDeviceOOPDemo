namespace GitProje.Contrats
{
    // 2 - Ağ bağlantısı olan cihazlar için arayüz
    public interface IConnectable
    {
        // Cihazın belirtilen ağ adı (SSID) ve şifre ile ağa bağlanmasını sağlar
        void ConnectToNetwork(string ssid, string password);
    }
}