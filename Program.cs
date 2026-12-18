namespace GIK299_L2_Labbgrupp17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Skapar en tom rad och skriver ut en välkomsttext samt en meny med alternativ för användaren att välja mellan.
            Console.WriteLine();
            Console.Write("Välkommen till temperaturprogrammet! \n\nSkriv in ett alternativ:\n0. Mata in en dag och få temperaturdata för den och de närliggande dagarna\n1. Få en lista över all temperaturdata i maj\n2. Få medeltemperatur\n3. Få min-temperatur\n4. Få max-temperatur\n5. Få typvärde\n6. Få median-temperatur\n7. Skapa en lista på datum i maj med temperaturer för angiven °C eller högre temperaturer(endast heltal):\n8. Sortera temperaturerna för maj i stigande ordning \n9. Avsluta program\n");

            //Läser in användarens val och sparar det i variabeln.
            string val = Console.ReadLine();

            //Skapar ett objekt av klassen TemperaturData för att kunna använda dess metoder samt en bool
            TemperaturData temperaturData = new TemperaturData();
            bool running = true;
            //Loopar igenom användarens val och anropar motsvarande metod i TemperaturData klassen. While loopen fortsätter fram till att variabeln running sätts till false.
            while (running)
            {
                //Switch satsen kollar användarens val och anropar motsvarande metod i TemperaturData klassen. När "9" matas in så sätts running till false och while loopen samt programmet avslutas.
                switch (val)
                {
                    case "0":
                        Console.WriteLine();
                        temperaturData.visaDatumTemp();
                        break;
                    case "1":
                        Console.WriteLine();
                        temperaturData.skrivUtTempInfo();
                        break;
                    case "2":
                        double medelTemp = temperaturData.beraknaMedelTemp();
                        Console.WriteLine($"\nMedeltemperaturen i maj är: {medelTemp:F2}°C");
                        break;
                    case "3":
                        int mintemp = temperaturData.beraknaMinTemp();
                        Console.WriteLine($"\nMin-temperaturen i maj var: {mintemp}°C");
                        break;
                    case "4":
                        int maxtemp = temperaturData.beraknaMaxTemp();
                        Console.WriteLine($"\nMax-temperaturen i maj var: {maxtemp}°C");
                        break;
                    case "5":
                        Console.WriteLine();
                        temperaturData.skrivUtTypvardeTemp();
                        break;
                    case "6":
                        int medianTemp = temperaturData.beraknaMedianTempVarde();
                        Console.WriteLine($"\nMedian-temperaturen i maj är: {medianTemp}°C");
                        break;
                    case "7":
                        Console.WriteLine();
                        temperaturData.skrivHogaTemperaturer();
                        break;
                    case "8":
                        Console.WriteLine();
                        temperaturData.sorteraTemp(true);
                        break;
                    case "9":
                        running = false;
                        Console.WriteLine("\nProgrammet avslutas.");
                        break;
                    default:
                        Console.WriteLine("\nOgiltigt val. Vänligen välj ett alternativ mellan 0 och 9.");
                        break;
                }
                // Skriver ut menyn igen om running är true, annars avslutas programmet.
                if (running)
                {
                    Console.Write("\nSkriv in ett alternativ:\n0. Mata in en dag och få temperaturdata för den och de närliggande dagarna\n1. Få en lista över all temperaturdata i maj\n2. Få medeltemperatur\n3. Få min-temperatur\n4. Få max-temperatur\n5. Få typvärde\n6. Få median-temperatur\n7. Skapa en lista på datum i maj med temperaturer för angiven °C eller högre temperaturer(endast heltal):\n8. Sortera temperaturerna för maj i stigande ordning\n9. Avsluta program\n");
                    val = Console.ReadLine();
                }
            }
        }
    }
}
