namespace GIK299_L2_Labbgrupp17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TemperaturData tempData = new TemperaturData();
            tempData.minTemp();
            Console.WriteLine($"Total temperatur: {tempData.minTemp()}");
        }
    }
}
