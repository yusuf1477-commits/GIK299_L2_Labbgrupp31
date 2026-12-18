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

    // USER STORY 5: få mediantemperaturen.
    // Medianen är mittenvärdet när temperaturerna står i storleksordning.
    // Returnerar double eftersom medianen blir ett decimaltal vid jämnt antal värden.
    public double BeraknaMedian()
    {
        // Vi sorterar en kopia så att originalet (dagarnas ordning) inte ändras.
        int[] sorterad = SkapaSorteradKopia();

        // 31 / 2 = 15 (heltalsdivision). Index 15 är mitten av 31 värden:
        // 15 värden före (index 0–14) och 15 värden efter (index 16–30).
        int mitten = sorterad.Length / 2;

        // % ger resten vid division. Rest 1 betyder udda antal värden (t.ex. 31).
        if (sorterad.Length % 2 == 1)
        {
            return sorterad[mitten];
        }
        else
        {
            // Jämnt antal: medianen är medelvärdet av de två mittersta.
            // 2.0 i stället för 2 så att svaret kan få decimaler.
            return (sorterad[mitten - 1] + sorterad[mitten]) / 2.0;
        }
    }

    // USER STORY 6: sortera stigande eller fallande.
    // stigande = true betyder kallast först, false betyder varmast först.
    public void SkrivUtSorterad(bool stigande)
    {
        // Vi sorterar KOPIOR, aldrig _temperaturer. Då står originalet kvar i
        // dagordning, och user story 1 och 8 fungerar även efter sorteringen.
        int[] sorteradeTemp = new int[_temperaturer.Length];
        int[] dagar = new int[_temperaturer.Length];

        // Fyll kopiorna: varje temperatur och dess dag hamnar på samma index.
        for (int i = 0; i < _temperaturer.Length; i++)
        {
            sorteradeTemp[i] = _temperaturer[i];
            dagar[i] = i + 1;
        }

        // Array.Sort med två arrayer sorterar den första (temperaturerna) stigande
        // och flyttar den andra (dagarna) på exakt samma sätt.
        // Så behåller vi kopplingen dag–temperatur. Array.Sort är inte LINQ.
        Array.Sort(sorteradeTemp, dagar);

        if (stigande)
        {
            Console.WriteLine("Sorterat stigande (kallast först):");

            // Framifrån: från lägsta till högsta temperatur.
            for (int i = 0; i < sorteradeTemp.Length; i++)
            {
                Console.WriteLine($"{dagar[i]} maj: {sorteradeTemp[i]} grader");
            }
        }
        else
        {
            Console.WriteLine("Sorterat fallande (varmast först):");

            // Bakifrån: samma sortering, men vi läser från högsta till lägsta.
            for (int i = sorteradeTemp.Length - 1; i >= 0; i--)
            {
                Console.WriteLine($"{dagar[i]} maj: {sorteradeTemp[i]} grader");
            }
        }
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

    // ===== Privata hjälpmetoder – används bara inuti klassen =====

    // Returnerar den högsta temperaturen. Ingen LINQ (.Max()) – vi letar med en loop.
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

    // Returnerar den lägsta temperaturen. Samma idé som HittaHogsta.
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

    // Skriver ut ALLA dagar som har en viss temperatur.
    // Används av flera user stories, så vi slipper skriva samma loop flera gånger.
    private void SkrivUtDagarMed(int temperatur)
    {
        for (int i = 0; i < _temperaturer.Length; i++)
        {
            if (_temperaturer[i] == temperatur)
            {
                Console.WriteLine($"  {i + 1} maj: {_temperaturer[i]} grader");
            }
        }
    }

    // Returnerar en sorterad kopia av temperaturerna (stigande).
    // Originalarrayen ändras inte. Array.Copy och Array.Sort är tillåtna (inte LINQ).
    private int[] SkapaSorteradKopia()
    {
        int[] kopia = new int[_temperaturer.Length];
        Array.Copy(_temperaturer, kopia, _temperaturer.Length);
        Array.Sort(kopia);
        return kopia;
    }
}