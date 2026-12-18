namespace GIK299_L2_Labbgrupp31;

// Klassen TemperaturAnalys ansvarar för en månads temperaturer (maj).
// Den äger arrayen med temperaturerna och har en metod per analys.
public class TemperaturAnalys
{
    // FÄLT: en array med 31 temperaturer, en per dag i maj.
    // Index 0 = 1 maj, index 1 = 2 maj ... index 30 = 31 maj.
    // Alltså: dag = index + 1, och index = dag - 1.
    // private = bara klassen själv får ändra arrayen (inkapsling).
    // int = hela grader, det räcker för en överblick och gör det enklare
    // att räkna fram den vanligaste temperaturen.
    private int[] _temperaturer = new int[31];

    // KONSTRUKTOR: körs automatiskt en gång när objektet skapas med new.
    public TemperaturAnalys()
    {
        // Motivering: vi genererar temperaturerna med Random i stället för att
        // skriva in 31 värden för hand. Spannet 5–20 grader är rimligt för maj.
        // Med bara 16 möjliga värden blir det ofta flera dagar med samma
        // temperatur, så vi kan testa "lika värden".
        Random slump = new Random();

        // for-loop eftersom vi behöver index för att veta vilket fack vi fyller.
        for (int i = 0; i < _temperaturer.Length; i++)
        {
            // Next(5, 21) ger ett heltal från 5 till 20 (21 är inte med).
            _temperaturer[i] = slump.Next(5, 21);
        }
    }

    // USER STORY 1: se temperaturen för varje dag.
    public void SkrivUtAlla()
    {
        Console.WriteLine("Temperaturer i maj:");

        // for-loop eftersom vi behöver index för att räkna ut dagen.
        for (int i = 0; i < _temperaturer.Length; i++)
        {
            int dag = i + 1;   // index börjar på 0, dagarna på 1
            Console.WriteLine($"{dag} maj: {_temperaturer[i]} grader");
        }
    }

    // USER STORY 2: få medeltemperaturen.
    // Returnerar ett double eftersom medelvärdet kan bli ett decimaltal.
    // Metoden räknar bara – utskriften sker i Main.
    public double BeraknaMedel()
    {
        int summa = 0;

        // foreach räcker här: vi behöver bara värdena, inte vilken dag de hör till.
        foreach (int temp in _temperaturer)
        {
            summa += temp;   // samma sak som summa = summa + temp
        }

        // (double) behövs: int / int ger ett heltal och decimalerna försvinner.
        // Exempel: 400 / 31 = 12, men (double)400 / 31 = 12,90...
        return (double)summa / _temperaturer.Length;
    }

    // USER STORY 3: hitta varmaste dagen och temperaturen.
    // Om flera dagar har samma högsta temperatur visas alla.
    public void SkrivUtVarmaste()
    {
        int hogsta = HittaHogsta();
        Console.WriteLine($"Varmaste temperaturen var {hogsta} grader, följande dag/dagar:");
        SkrivUtDagarMed(hogsta);
    }

    // USER STORY 4: hitta kallaste dagen och temperaturen.
    // Om flera dagar har samma lägsta temperatur visas alla.
    public void SkrivUtKallaste()
    {
        int lagsta = HittaLagsta();
        Console.WriteLine($"Kallaste temperaturen var {lagsta} grader, följande dag/dagar:");
        SkrivUtDagarMed(lagsta);
    }

    // Hjälpmetod: returnerar den högsta temperaturen i arrayen.
    // private eftersom den bara används inuti klassen.
    // Ingen LINQ (.Max()) – vi letar själva med en loop.
    private int HittaHogsta()
    {
        // Börja med första värdet och byt när vi hittar ett högre.
        int hogsta = _temperaturer[0];

        foreach (int temp in _temperaturer)
        {
            if (temp > hogsta)
            {
                hogsta = temp;
            }
        }

        return hogsta;
    }

    // Hjälpmetod: returnerar den lägsta temperaturen i arrayen.
    // Samma idé som HittaHogsta, men vi byter när vi hittar ett lägre värde.
    private int HittaLagsta()
    {
        int lagsta = _temperaturer[0];

        foreach (int temp in _temperaturer)
        {
            if (temp < lagsta)
            {
                lagsta = temp;
            }
        }

        return lagsta;
    }

    // Hjälpmetod: skriver ut ALLA dagar som har en viss temperatur.
    // Används av både user story 3 och 4, så vi slipper skriva samma loop två gånger.
    private void SkrivUtDagarMed(int temperatur)
    {
        // for-loop eftersom vi behöver index för att räkna ut dagen.
        for (int i = 0; i < _temperaturer.Length; i++)
        {
            if (_temperaturer[i] == temperatur)
            {
                Console.WriteLine($"  {i + 1} maj: {_temperaturer[i]} grader");
            }
        }
    }

    // USER STORY 5: få mediantemperaturen.
    public double BeraknaMedian()
    {
        // TODO
        return 0;
    }

    // USER STORY 6: sortera stigande eller fallande.
    // stigande = true betyder lägst först, false betyder högst först.
    public void SkrivUtSorterad(bool stigande)
    {
        // TODO: sortera en kopia, inte _temperaturer, och visa rätt dag för varje temperatur.
        Console.WriteLine("User story 6 är inte klar än.");
    }

    // USER STORY 7: visa alla dagar över ett tröskelvärde.
    public void SkrivUtOverTroskel(int troskel)
    {
        // TODO
        Console.WriteLine("User story 7 är inte klar än.");
    }

    // USER STORY 8: ange en dag och se dagen före, dagen och dagen efter.
    public void SkrivUtGrannar(int dag)
    {
        // TODO: 1 maj har ingen dag före, 31 maj ingen dag efter.
        Console.WriteLine("User story 8 är inte klar än.");
    }

    // USER STORY 9: få den vanligaste temperaturen.
    public void SkrivUtVanligaste()
    {
        // TODO: finns flera lika vanliga temperaturer ska alla visas.
        Console.WriteLine("User story 9 är inte klar än.");
    }
}