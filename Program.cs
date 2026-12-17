namespace GIK299_L2_Labbgrupp17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TemperaturData data = new TemperaturData();
            data.getTempInfo();
            Console.WriteLine("Stigande:");
            data.sortTemp(true);
            Console.WriteLine("Fallande:");
            data.sortTemp(false);
            Console.WriteLine("Original igen:");
            data.getTempInfo();
            Console.ReadLine();

         
        }
    }
}
