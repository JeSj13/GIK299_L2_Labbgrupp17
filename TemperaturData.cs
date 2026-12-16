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

        public int maxTemp()
        {
            int max = int.MinValue;
            
            foreach (int value in temp)
            {
                if (value > max)
                    max = value;
            }
            return max;

        }

        public void sortTemp()
        {
            Array.Copy(temp, day)
           string[] day = new string[temp.Length];
            for (int i = 0; i < day.Length; i++)
            {
                day[i] = i;
            }
            Array.Sort(day, temp)
           

        }
        
    }
}
