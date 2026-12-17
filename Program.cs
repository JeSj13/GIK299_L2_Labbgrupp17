namespace GIK299_L2_Labbgrupp17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TemperaturData tempData = new TemperaturData();
            tempData.totalTemp();
            Console.WriteLine($"Total temperatur: {tempData.totalTemp()}");
            tempData.datumTemp();
            Console.ReadKey();

            int minTemp = tempData.minTemp();
            tempData.getTempInfo();
            Console.WriteLine($"Minsta temperatur: {minTemp}");
            Console.ReadLine();

            tempData.typvardeTemp();
            Console.ReadKey();

            tempData.hogaTemperaturer();
            Console.ReadKey();
        }
    }
}
