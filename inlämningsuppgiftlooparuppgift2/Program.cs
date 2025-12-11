using System;


namespace inlämningsuppgiftlooparuppgift2
{
     class Program
    {
        static void Main(string[] args)
        {
            int tal;

            do
            {
                Console.Write("Skriv in ett heltal: ");
                tal = int.Parse(Console.ReadLine());
            }
            while (tal != 0);

            Console.WriteLine("Du skrev 0, programmet avslutas.");


        }
    }
}
