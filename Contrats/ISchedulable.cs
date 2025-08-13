namespace GitProje.Contrats
{
    // 3 - Zamanlamaya dayalı görev yapabilen cihazlar için arayüz
    public interface ISchedulable
    {
        // Belirtilen tarih ve saat için bir görev planlar
        void ScheduleTask(DateTime dateTime, string task);
    }
}