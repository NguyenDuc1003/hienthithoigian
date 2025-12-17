public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Hiển thị thời gian hệ thống");
        DateTime time = DateTime.Now;
        Console.WriteLine("Thời gian hiện tại: " + time.ToString("HH:mm:ss dd/MM/yyyy"));
    }
}