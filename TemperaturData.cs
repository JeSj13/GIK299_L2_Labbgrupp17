using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_L2_Labbgrupp17
{
	internal class TemperaturData
	{
		private int[] temp;
        //Nedan fram till getTempinfo skapar en array med 31 platser som fylls med slumpmässiga temperaturer mellan 14 och 30 grader.
        public TemperaturData()
        {
            temp = new int[31];
            randTempInfo();
        }
    private void randTempInfo()
        {
            Random rand = new Random();
            for (int info = 0; info < temp.Length; info++)
            {
                temp[info] = rand.Next(14, 31);
            }
        }

        //getTempInfo skriver ut alla temperaturer i arrayen med en loop.
        public void getTempInfo()
        {
            for (int info = 0; info < temp.Length; info++)
            {
                Console.WriteLine($"Maj {info + 1}: {temp[info]}°C");
            }
        }

        //Drar ihop alla temperaturer i arrayen och returnerar summan.
        public int totalTemp()
        {
            int total = 0;
            for (int info = 0; info < temp.Length; info++)
            {
                total += temp[info];
            }
            return total;
        }

        public double medelTemp()
        {
            double total = totalTemp();
            double medel = total / temp.Length;
            return medel;
        }

        public void datumTemp()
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

        public void typvardeTemp()
        {
            int[] antal = new int[temp.Length];
            int antalTraffar = 0;

            for (int index=0; index < temp.Length; index++)
            {
                for (int jamfor = 0; jamfor < temp.Length; jamfor++)
                {
                    if (temp[jamfor] == temp[index])
                    {
                        antal[index]++;
                    }
                }

                if (antal[index] > antalTraffar)
                {
                    antalTraffar = antal[index];
                }
            }

            if (antalTraffar == 1)
            {
                Console.WriteLine("Det finns inget typvärde i temperaturerna.");
                return;
            }
           
            Console.WriteLine($"Typvärde ({antalTraffar}) gånger:");

            for (int index = 0; index < temp.Length; index++)
            {
                if (antal[index] != antalTraffar)
                {
                    continue;
                }

                bool redanUtskriven = false;

                for (int tidigare = 0; tidigare < index; tidigare++)
                {
                    if (temp[tidigare] == temp[index])
                    {
                        redanUtskriven = true;
                        break;
                    }
                }

                if (!redanUtskriven)
                {
                    Console.WriteLine($"  {temp[index]}°C");
                }
            }
        }
        // Tar reda på vilken temperatur som är lägst i arrayen
        public int minTemp()
        {
            int min = int.MaxValue;
            
            foreach (int value in temp)
            {
                if (value < min)
                    min = value;
            }
            return min;

        }
        // Tar reda på vilken temperatur som är högst i arrayen
        public void int maxTemp()
        {
            int max = int.MinValue;
            
            foreach (int value in temp)
            {
                if (value > max)
                    max = value;
            
            }
            return max;

        }
        //Metod för minTemp och maxTemp så att de kan skriva ut alla dagar som de delar samma värde med
        public void skrivUtDag(int temperaturer)
        {
            for (int info = 0; info < temp.Length; info++)
            {
                if (temp[info] == temperaturer)
                {
                    Console.WriteLine($"Maj {info + 1}: {temp[info]}°C");
                }
            }
     
        }


        //Skriver ut datum där temperaturen är 26 grader eller mer. 
        public void hogaTemperaturer()
        {
            Console.WriteLine("Lista på datum i maj med temperaturer på 26 grader °C eller mer:");

            for (int index = 0; index < temp.Length; index++)
            {
                if (temp[index] >= 26)
                {
                    Console.WriteLine($"Maj {index + 1} var det {temp[index]}°C");
                }
            }
        }

        public void sortTemp(bool stigande)
        {
            int[] sortedTemp = new int[temp.Length];
            Array.Copy(temp, sortedTemp, temp.Length);
           
            int[] day = new int[temp.Length];
            for (int i = 0; i < day.Length; i++)
            {
                day[i] = i + 1;
            }
            Array.Sort(sortedTemp, day);

            if (!stigande)
            {
                Array.Reverse(sortedTemp);
                Array.Reverse(day);
            }
            
            for (int i = 0; i < sortedTemp.Length; i++)
            {
                Console.WriteLine($"Maj {day[i]}: {sortedTemp[i]}°C");
            }
           

        }

        public int medianTempVarde()  //Metoden returnerar temperatur medianvärdet. Fungerar inte just nu då arrayen ej är sorterad.
        {
            int[] sortedTemp = new int[temp.Length];
            Array.Copy(temp, sortedTemp, temp.Length);
           
            int[] ordning = new int[temp.Length];
            for (int i = 0; i < ordning.Length; i++)
            {
                ordning[i] = i + 1;
            }
            Array.Sort(sortedTemp, ordning);
            return sortedTemp[15];  //Annars fungerar även temp.Length/2, dock i detta scenario är det alltid index 15 då arrayen alltid har 31 platser.
        }

    }
}
