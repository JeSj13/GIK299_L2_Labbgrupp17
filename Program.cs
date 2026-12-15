namespace GIK299_L2_Labbgrupp17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TemperaturData tempData = new TemperaturData();
            int minTemp = tempData.minTemp();
            tempData.getTempInfo();
            Console.WriteLine($"Minsta temperatur: {minTemp}");
            Console.ReadLine();
        }
    }
}
