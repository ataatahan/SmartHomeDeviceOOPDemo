// Gerekli namespace'leri içeri aktarıyoruz
using GitProje.Contrats; // Arayüz tanımları (IConnectable, ISchedulable vs.)
using GitProje.Entities; // Cihaz sınıfları (SmartLight, SmartThermostat, SecurityCamera)

namespace GitProje
{
    class Program
    {
        // Uygulamada kullanılacak akıllı cihazların listesi
        static List<SmartDevice> devices = new List<SmartDevice>
        {
            new SmartLight("Salon Lambası"),
            new SmartThermostat("Oda Termostatı"),
            new SecurityCamera("Giriş Kamerası")
        };

        static void Main(string[] args)
        {
            bool exit = false;

            // Ana menü döngüsü
            while (!exit)
            {
                // Menü başlığı ve seçenekler
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n--- Cihaz Yönetim Paneli ---");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("[1] Tüm cihazları listele");
                Console.WriteLine("[2] Internete bağlanabilen cihazları listele");
                Console.WriteLine("[3] Zamanlanabilir cihazları listele");
                Console.WriteLine("[4] Aktif çalıştırılabilir cihazlar");
                Console.WriteLine("[0] Çıkış");
                Console.ResetColor();

                // Kullanıcıdan seçim alınıyor
                Console.Write("Seçiminiz: ");
                string choice = Console.ReadLine();

                // Seçime göre işlem yapılır
                switch (choice)
                {
                    case "1":
                        ListDevices(devices); // Tüm cihazları listele
                        break;
                    case "2":
                        ListDevices(devices.Where(d => d is IConnectable).ToList()); // Ağa bağlanabilen cihazları listele
                        break;
                    case "3":
                        ListDevices(devices.Where(d => d is ISchedulable).ToList()); // Zamanlanabilir cihazları listele
                        break;
                    case "4":
                        ListDevices(devices); // Aktif çalıştırılabilir cihazlar (şu an tüm cihazlar)
                        break;
                    case "0":
                        // Çıkış onayı alınıyor
                        Console.Write("Çıkmak istediğinize emin misiniz? [E / H]: ");
                        string exist = Console.ReadLine();
                        exit = ConfirmExit(exit, exist);
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        break;
                }
            }
        }

        // Cihazları listeleyen ve kullanıcıya seçim yaptıran metot
        static void ListDevices(List<SmartDevice> list)
        {
            Console.WriteLine("\n--- Cihazlar ---");
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"[{i}] {list[i].Name}");
            }

            Console.Write("İşlem yapmak istediğiniz cihazın numarasını girin: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index >= 0 && index < list.Count)
            {
                ManageDevice(list[index]); // Seçilen cihazı yönet
            }
            else
            {
                Console.WriteLine("Geçersiz seçim.");
            }
        }

        // Seçilen cihazla ilgili işlemleri yöneten metot
        static void ManageDevice(SmartDevice device)
        {
            bool back = false;

            while (!back)
            {
                // Cihaz yönetim menüsü
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\n--- {device.Name} Yönetimi ---");
                Console.WriteLine("[1] Aç");
                Console.WriteLine("[2] Kapat");
                Console.WriteLine("[3] Durumu Göster");

                // Cihaz türüne göre özel işlemler
                if (device is SmartLight light)
                    Console.WriteLine("[4] Parlaklık Ayarla");

                if (device is SmartThermostat thermostat)
                    Console.WriteLine("[5] Sıcaklık Ayarla");

                if (device is SecurityCamera camera)
                {
                    Console.WriteLine("[6] Kayıt Başlat");
                    Console.WriteLine("[7] Kayıt Durdur");
                }

                if (device is IConnectable)
                    Console.WriteLine("[8] Ağa Bağlan");

                if (device is ISchedulable)
                    Console.WriteLine("[9] Görev Zamanla");

                Console.WriteLine("[0] Geri Dön");
                Console.ResetColor();

                Console.Write("Seçiminiz: ");
                string input = Console.ReadLine();

                // Seçilen işleme göre cihaz üzerinde işlem yapılır
                switch (input)
                {
                    case "1": device.TurnOn(); break;
                    case "2": device.TurnOff(); break;
                    case "3": device.ShowStatus(); break;
                    case "4":
                        if (device is SmartLight l)
                        {
                            Console.Write("Parlaklık (0-100): ");
                            if (int.TryParse(Console.ReadLine(), out int b))
                                l.SetBrightness(b);
                        }
                        break;
                    case "5":
                        if (device is SmartThermostat t)
                        {
                            Console.Write("Sıcaklık (10-35): ");
                            if (double.TryParse(Console.ReadLine(), out double temp))
                                t.SetTemperature(temp);
                        }
                        break;
                    case "6":
                        if (device is SecurityCamera c)
                            c.StartRecording();
                        break;
                    case "7":
                        if (device is SecurityCamera c2)
                            c2.StopRecording();
                        break;
                    case "8":
                        if (device is IConnectable conn)
                        {
                            Console.Write("SSID: ");
                            string ssid = Console.ReadLine();
                            Console.Write("Şifre: ");
                            string pass = Console.ReadLine();
                            conn.ConnectToNetwork(ssid, pass);
                        }
                        break;
                    case "9":
                        if (device is ISchedulable sched)
                        {
                            Console.Write("Görev adı: ");
                            string task = Console.ReadLine();
                            Console.Write("Tarih (yyyy-MM-dd HH:mm): ");
                            if (DateTime.TryParse(Console.ReadLine(), out DateTime dt))
                                sched.ScheduleTask(dt, task);
                        }
                        break;
                    case "0":
                        back = true; // Yönetim menüsünden çık
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        break;
                }
            }
        }

        // Çıkış işlemini onaylayan metot
        static bool ConfirmExit(bool exit, string exist)
        {
            if (exist.ToLower() == "e")
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("Programdan çıkılıyor...");
                Thread.Sleep(1000);
                Console.ResetColor();
                exit = true;
            }
            else if (exist.ToLower() == "h")
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine("Program devam ediyor...");
                Console.ResetColor();
                Thread.Sleep(1000);
            }
            else
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("HATALI SEÇIM YAPTINIZ...");
                Thread.Sleep(1000);
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine("SEÇİM EKRANINA DÖNÜYORSUNUZ...");
                Console.ResetColor();
                Thread.Sleep(1000);

                // Tekrar onay al
                Console.Write("Çıkmak istediğinize emin misiniz? [E / H]: ");
                string exist2 = Console.ReadLine();

                exit = ConfirmExit(exit, exist2);
            }
            return exit;
        }
    }
}