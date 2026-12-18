namespace GIK299_L2_Labbgrupp17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine();
            Console.Write("Välkommen till temperaturprogrammet! \n\nSkriv in ett alternativ:\n1. Få en lista över all temperaturdata i maj\n2. Få medeltemperatur\n3. Få min-temperatur\n4. Få max-temperatur\n5. Få typvärde\n6. Få median-temperatur\n7. Visa datum där temperaturen är eller överstiger 26°C\n8. Sortera temperaturerna för maj i stigande ordning \n9. Avsluta program\n");

            string val = Console.ReadLine();

            TemperaturData temperaturData = new TemperaturData();
            bool running = true;
            while(running)
            {
                switch (val)
                {
                    case "1":
                        Console.WriteLine();
                        temperaturData.getTempInfo();
                        break;
                    case "2":
                        double medelTemp = temperaturData.medelTemp();
                        Console.WriteLine($"\nMedeltemperaturen i maj är: {medelTemp}°C");
                        break;
                    case "3":
                        int mintemp = temperaturData.minTemp();
                        Console.WriteLine($"\nMin-temperaturen i maj var: {mintemp}°C");
                        break;
                    case "4":
                        int maxtemp = temperaturData.maxTemp();
                        Console.WriteLine($"\nMax-temperaturen i maj var: {maxtemp}°C");
                        break;
                    case "5":
                        Console.WriteLine();
                        temperaturData.typvardeTemp();
                        break;
                    case "6":
                        int medianTemp = temperaturData.medianTempVarde();
                        Console.WriteLine($"\nMedian-temperaturen i maj är: {medianTemp}°C");
                        break;
                    case "7":
                        Console.WriteLine();
                        temperaturData.hogaTemperaturer();
                        break;
                    case "8":
                        Console.WriteLine();
                        temperaturData.sortTemp(true);
                        break;
                    case "9":
                        running = false;
                        Console.WriteLine("\nProgrammet avslutas.");
                        break;
                    default:
                        Console.WriteLine("\nOgiltigt val. Vänligen välj ett alternativ mellan 1 och 8.");
                        break;
                }
                if (running)
                {
                    Console.Write("\nSkriv in ett alternativ:\n1. Få en lista över all temperaturdata i maj\n2. Få medeltemperatur\n3. Få min-temperatur\n4. Få max-temperatur\n5. Få typvärde\n6. Få median-temperatur\n7. Visa datum där temperaturen är eller överstiger 26°C\n8. Sortera temperaturerna för maj i stigande ordning\n9. Avsluta program\n");
                    val = Console.ReadLine();
                }
            }
        }
    }
}
