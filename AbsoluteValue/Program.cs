namespace IntroOpgaverH1
{
    class Program
    {
        static void Main(string[] args)
        {
            // Test funktionen med et positivt og et negativt tal
            Console.WriteLine(AbsoluteValue(6832));   // Vil udskrive: 6832
            Console.WriteLine(AbsoluteValue(-392));   // Vil udskrive: 392
        }

        // Funktion der returnerer den absolutte værdi (altid positiv)
        static int AbsoluteValue(int number)
        {
            // Tjek om tallet er negativt
            if (number < 0)
            {
                // Hvis negativt: gang med -1 (negativt gange negativt = positivt)
                return -number;
            }
            else
                // Hvis positivt eller nul: returner tallet som det er
                return number;
        }
    }
}
