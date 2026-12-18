namespace GIK299_L2_Labbgrupp31;

class Program
{
    static void Main(string[] args)
    {
        // Skapa ett objekt av klassen. Konstruktorn fyller arrayen automatiskt.
        TemperaturAnalys maj = new TemperaturAnalys();

        // Menyn visas om och om igen tills Disa väljer 0.
        bool programmetKor = true;

        while (programmetKor)
        {
            Console.WriteLine();
            Console.WriteLine("=== Disas temperaturanalys – maj ===");
            Console.WriteLine("1. Visa temperaturen för varje dag");
            Console.WriteLine("2. Medeltemperatur");
            Console.WriteLine("3. Varmaste dagen");
            Console.WriteLine("4. Kallaste dagen");
            Console.WriteLine("5. Mediantemperatur");
            Console.WriteLine("6. Sortera temperaturerna");
            Console.WriteLine("7. Dagar över ett tröskelvärde");
            Console.WriteLine("8. Visa en dag med dagen före och efter");
            Console.WriteLine("9. Vanligaste temperaturen");
            Console.WriteLine("0. Avsluta");

            int val = LasInHeltal("Välj (0-9): ", 0, 9);
            Console.WriteLine();

            // switch väljer vilken kod som körs beroende på val.
            // Alla analyser anropas via objektet maj.
            switch (val)
            {
                case 1:
                    maj.SkrivUtAlla();
                    break;
                case 2:
                    // :F1 betyder "visa med en decimal"
                    Console.WriteLine($"Medeltemperatur: {maj.BeraknaMedel():F1} grader");
                    break;
                case 3:
                    maj.SkrivUtVarmaste();
                    break;
                case 4:
                    maj.SkrivUtKallaste();
                    break;
                case 5:
                    Console.WriteLine($"Mediantemperatur: {maj.BeraknaMedian()} grader");
                    break;
                case 6:
                    int ordning = LasInHeltal("1 = stigande, 2 = fallande: ", 1, 2);
                    maj.SkrivUtSorterad(ordning == 1);
                    break;
                case 7:
                    int troskel = LasInHeltal("Ange tröskelvärde i grader: ", -50, 50);
                    maj.SkrivUtOverTroskel(troskel);
                    break;
                case 8:
                    int dag = LasInHeltal("Ange dag (1-31): ", 1, 31);
                    maj.SkrivUtGrannar(dag);
                    break;
                case 9:
                    maj.SkrivUtVanligaste();
                    break;
                case 0:
                    programmetKor = false;
                    Console.WriteLine("Hej då!");
                    break;
            }

            // Paus så att Disa hinner läsa resultatet innan menyn visas igen.
            if (programmetKor)
            {
                Console.WriteLine();
                Console.Write("Tryck Enter för att komma tillbaka till menyn...");
                Console.ReadLine();
            }
        }
    }

    // Läser in ett heltal mellan min och max från tangentbordet.
    // TryParse kraschar inte om användaren skriver text, och while-loopen
    // frågar igen tills värdet är ett giltigt heltal inom gränserna.
    static int LasInHeltal(string fraga, int min, int max)
    {
        int tal;
        Console.Write(fraga);

        while (!int.TryParse(Console.ReadLine(), out tal) || tal < min || tal > max)
        {
            Console.Write($"Ogiltigt värde. Ange ett heltal mellan {min} och {max}: ");
        }

        return tal;
    }
}