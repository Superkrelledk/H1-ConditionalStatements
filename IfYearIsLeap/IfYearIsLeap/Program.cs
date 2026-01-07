using System;

namespace IntroOpgaverH1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(IfYearsLeap(new int[] { 2016 }));    // true
            
            Console.WriteLine(IfYearsLeap(new int[] { 2018 }));  // false
        }

        // Funktion der tjekker om årstal er lige eller ulige
        // Returnerer true hvis året er lige, false hvis det er ulige
        static bool IsEvenYear(int year)
        {
            return year % 2 == 0;
        }

        // Metode der tjekker om årstallet er et skudår
        // Returnerer true hvis året er et skudår, false ellers
        static bool IfYearsLeap(int[] numbers)
        {
            // Tag første element fra arrayet
            int year = numbers[0];
            
            if (year % 4 != 0)
            {
                return false;
            }

            else if (year % 100 == 0 && year % 400 != 0)
            {
                return false;
            }
            
            else
            {
                return true;
            }
        }
    }
}
