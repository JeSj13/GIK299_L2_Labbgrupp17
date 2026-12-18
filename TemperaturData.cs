using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_L2_Labbgrupp17
{
	internal class TemperaturData
	{
		private int[] temp;
        //Nedan fram till skrivUtTempInfo skapar en array med 31 platser som fylls med slumpmässiga temperaturer mellan 14 och 30 grader.
        public TemperaturData()
        {
            temp = new int[31];
            slumpaTempInfo();
        }
        // Vi valde att köra slumpade tal för kunna köra olika temperaturer hela tiden för att få ett hållbart program.
        // Det är inte hållbart för oss att skriva in varje värde i arrayen varje gång vi vill ha nya värden eller skapa en ny array.
        private void slumpaTempInfo()
        {
            Random rand = new Random();
            for (int info = 0; info < temp.Length; info++)
            {
                temp[info] = rand.Next(14, 31);
            }
        }

        //skrivUtTempInfo skriver ut alla temperaturer i arrayen med en loop.
        public void skrivUtTempInfo()
        {
            for (int info = 0; info < temp.Length; info++)
            {
                Console.WriteLine($"Maj {info + 1}: {temp[info]}°C");
            }
        }

        //Drar ihop alla temperaturer i arrayen och returnerar summan. Behövs för att beräkna medeltemperaturen.
        public int beraknaTotalTemp()
        {
            int total = 0;
            for (int info = 0; info < temp.Length; info++)
            {
                total += temp[info];
            }
            return total;
        }

        //Beräknar medeltemperaturen genom att ta summan av alla temperaturer och dividera med antalet temperaturer i arrayen.
        public double beraknaMedelTemp()
        {
            double total = beraknaTotalTemp();
            double medel = total / temp.Length;
            return medel;
        }

        //visaDatumTemp och visaDag tar in ett datum från användaren och skriver ut temperaturen för det datumet samt dagen före och dagen efter.
        //Specifikt visaDatumTemp beräknar indexet för det datum som användaren anger och skickar det till visaDag som skriver ut temperaturen för det datumet.
        public void visaDatumTemp()
        {
            int datum;
            Console.Write("Ange ett datum i maj (1-31): ");
            while (!int.TryParse(Console.ReadLine(), out datum) || datum < 1 || datum > 31)
            {
                Console.WriteLine("Du måste ange ett giltigt datum i maj med siffror (1-31). ");
            }

            visaDag("Valt datum:", datum);
            visaDag("Dagen före:", datum - 1);
            visaDag("Dagen efter:", datum + 1);
        }
        //visaDag tar in ett datum och skriver ut temperaturen för det datumet. Om datumet är utanför intervallet 1-31 så skrivs ett felmeddelande ut.
        private void visaDag(string vilkenDag, int datum)
        {
            int index = datum - 1;

            if (index >= 0 && index < temp.Length)
            {
                Console.WriteLine($"{vilkenDag} Den {datum} maj så var det {temp[index]}°C");
            }
            else
            {
                Console.WriteLine($"{vilkenDag} {datum} maj finns inte, {datum} är inte ett giltigt datum i maj.");
            }
        }

        //skrivUtTypvardeTemp beräknar typvärdet för temperaturerna i arrayen. Den räknar hur många gånger varje temperatur förekommer och hittar den temperatur som förekommer flest gånger.
        public void skrivUtTypvardeTemp()
        {
            //Skapar en array som håller reda på hur många gånger varje temperatur förekommer.
            int[] antal = new int[temp.Length];
            int antalTraffar = 0;
            //Räknar hur många gånger varje temperatur förekommer i arrayen och sparar det i antal arrayen.
            for (int index=0; index < temp.Length; index++)
            {
                for (int jamfor = 0; jamfor < temp.Length; jamfor++)
                {
                    if (temp[jamfor] == temp[index])
                    {
                        antal[index]++;
                    }
                }
                //Hittar den temperatur som förekommer flest gånger.
                if (antal[index] > antalTraffar)
                {
                    antalTraffar = antal[index];
                }
            }

            //Om det bara finns ett typvärde så skrivs ett meddelande ut och metoden avslutas.
            if (antalTraffar == 1)
            {
                Console.WriteLine("Det finns inget typvärde i temperaturerna.");
                return;
            }
           
            Console.WriteLine($"Typvärde ({antalTraffar}) gånger:");

            //Skriver ut alla temperaturer som förekommer flest gånger, utan att skriva ut samma temperatur flera gånger.
            for (int index = 0; index < temp.Length; index++)
            {
                //Om antalet gånger som temperaturen förekommer inte är lika med det högsta antalet gånger så fortsätter loopen till nästa temperatur.
                if (antal[index] != antalTraffar)
                {
                    continue;
                }

                bool redanUtskriven = false;
                //Loopar igenom alla tidigare temperaturer för att se om den aktuella temperaturen redan har skrivits ut.
                for (int tidigare = 0; tidigare < index; tidigare++)
                {
                    //Om temperaturen redan har skrivits ut så sätts redanUtskriven till true och loopen bryts.
                    if (temp[tidigare] == temp[index])
                    {
                        redanUtskriven = true;
                        break;
                    }
                }
                //Om temperaturen inte redan har skrivits ut så skrivs den ut.
                if (!redanUtskriven)
                {
                    Console.WriteLine($"  {temp[index]}°C");
                }
            }
        }

        //beraknaMinTemp beräknar lägsta temperaturen genom att loopa igenom alla temperaturer och hålla reda på det lägsta värdet.
        public int beraknaMinTemp()
        {
            int min = int.MaxValue;
            
            foreach (int value in temp)
            {
                if (value < min)
                    min = value;
            }
            return min;

        }

        //beraknaMaxTemp gör samma sak som beraknaMinTemp men letar istället efter det högsta värdet.
        public int beraknaMaxTemp()
        {
            int max = int.MinValue;
            
            foreach (int value in temp)
            {
                if (value > max)
                    max = value;
            
            }
            return max;

        }
        //Metod för beraknaMinTemp och beraknaMaxTemp så att de kan skriva ut alla dagar som de delar samma värde med
        public void skrivUtDag(int temperaturer)
        {
            for (int info = 0; info < temp.Length; info++)
            {
                if (temp[info] == temperaturer)
                {
                    Console.WriteLine();
                    Console.WriteLine($"Maj {info + 1}: {temp[info]}°C");
                }
            }
     
        }


        //Ber användaren mata in en temperatur och skriver ut datum där temperaturen är lika med eller högre än den angivna temperaturen.
        public void skrivHogaTemperaturer()
        {
            //Ber användaren mata in en temperatur och kontrollerar att det är ett heltal.
            Console.WriteLine("Mata in en temperatur (heltal):");
            int angivenTemp;
            while (!int.TryParse(Console.ReadLine(), out angivenTemp))
            {
                Console.WriteLine("Ogiltigt värde, ange ett heltal:");
            }
            //Loopar igenom temperaturerna och skriver ut datum där temperaturen är lika med eller högre än den angivna temperaturen.
            int antal = 0;
            for (int index = 0; index < temp.Length; index++)
            {
                if (temp[index] >= angivenTemp)
                {
                    //Skriver ut datum och temperatur för de datum som uppfyller villkoret.
                    Console.WriteLine($"Maj {index + 1} var det {temp[index]}°C");
                    antal++;
                }
            }
            //Om det inte finns några datum med temperaturer lika med eller högre än den angivna temperaturen så skrivs detta ut till användaren.
            if (antal == 0)
            {
                Console.WriteLine($"Det finns inga datum i maj med temperaturer på {angivenTemp}°C eller högre.");
            }

        }
        // Sorterar en arraykopia stigande eller fallande baserad på om bool är true eller false
        public void sorteraTemp(bool stigande)
        {
            int[] sorteradTemp = new int[temp.Length];
            Array.Copy(temp, sorteradTemp, temp.Length);
           
            int[] day = new int[temp.Length];
            for (int i = 0; i < day.Length; i++) //skapar en ny array för specifikt dagarna då det behövs varas separat då sort flyttar bara på värden inte index platser.
            {
                day[i] = i + 1;
            }
            Array.Sort(sorteradTemp, day);

            if (!stigande)
            // Om stigande är false reversar den arrayerna, detta gör inget för tillfället då den inte används i UX. Finns att lägga till vid behov.
            {
                Array.Reverse(sorteradTemp);
                Array.Reverse(day);
            }
            // Skriver ut allt som sorterats
            for (int i = 0; i < sorteradTemp.Length; i++)
            {
                Console.WriteLine($"Maj {day[i]}: {sorteradTemp[i]}°C");
            }
           

        }

        //beraknaMedianTempVarde beräknar median temperaturen genom att sortera temperaturerna i stigande ordning och returnera värdet i mitten av arrayen.
        public int beraknaMedianTempVarde()
        {
            //Skapar en kopia av temp arrayen för att sortera den utan att ändra originalet.
            int[] sorteradTemp = new int[temp.Length];
            Array.Copy(temp, sorteradTemp, temp.Length);

            //Sorterar den kopierade arrayen i stigande ordning.
            Array.Sort(sorteradTemp);
            //Returnerar median värdet som är det 16:e elementet i den sorterade arrayen (index 15). Fungerar eftersom att arrayen alltid har 31 element, går även att använda sorteradTemp.Length / 2 för att hitta median indexet.
            return sorteradTemp[15];
        }

    }
}
