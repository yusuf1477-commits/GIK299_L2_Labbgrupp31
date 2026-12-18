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
    // "Över" betyder strikt större än, alltså inte lika med tröskelvärdet.
    public void SkrivUtOverTroskel(int troskel)
    {
        Console.WriteLine($"Dagar med temperatur över {troskel} grader:");

        // Räknare så att vi kan säga till om ingen dag uppfyllde villkoret.
        int antal = 0;

        // for-loop eftersom vi behöver index för att visa dagen.
        for (int i = 0; i < _temperaturer.Length; i++)
        {
            if (_temperaturer[i] > troskel)
            {
                Console.WriteLine($"  {i + 1} maj: {_temperaturer[i]} grader");
                antal++;
            }
        }

        if (antal == 0)
        {
            Console.WriteLine("  Ingen dag var varmare än tröskelvärdet.");
        }
    }

    // USER STORY 8: ange en dag och se dagen före, dagen och dagen efter.
    public void SkrivUtGrannar(int dag)
    {
        // Klassen skyddar sig själv: en ogiltig dag avvisas här också,
        // även om Main redan kontrollerar inmatningen.
        if (dag < 1 || dag > _temperaturer.Length)
        {
            Console.WriteLine("Ogiltig dag. Maj har dag 1–31.");
            return;
        }

        int index = dag - 1;   // dagen börjar på 1, index på 0

        // Dagen före – finns inte för 1 maj.
        if (dag == 1)
        {
            Console.WriteLine("Dagen före:  finns inte (1 maj är första dagen i maj)");
        }
        else
        {
            Console.WriteLine($"Dagen före:  {dag - 1} maj: {_temperaturer[index - 1]} grader");
        }

        Console.WriteLine($"Vald dag:    {dag} maj: {_temperaturer[index]} grader");

        // Dagen efter – finns inte för 31 maj.
        if (dag == _temperaturer.Length)
        {
            Console.WriteLine("Dagen efter: finns inte (31 maj är sista dagen i maj)");
        }
        else
        {
            Console.WriteLine($"Dagen efter: {dag + 1} maj: {_temperaturer[index + 1]} grader");
        }
    }

    // USER STORY 9: få den vanligaste temperaturen.
    // Om flera temperaturer är lika vanliga visas alla, tillsammans med dagarna.
    // Vi lagrar hela grader (int), så ingen avrundning behövs. Hade vi lagrat
    // decimaltal hade vi avrundat med Math.Round innan vi räknade.
    public void SkrivUtVanligaste()
    {
        int lagsta = HittaLagsta();
        int hogsta = HittaHogsta();

        // Steg 1: hitta hur många gånger den vanligaste temperaturen förekommer.
        // Vi provar varje temperatur från lägsta till högsta.
        int flestGanger = 0;

        for (int temp = lagsta; temp <= hogsta; temp++)
        {
            int antal = RaknaForekomster(temp);

            if (antal > flestGanger)
            {
                flestGanger = antal;
            }
        }

        // Steg 2: skriv ut ALLA temperaturer som förekommer lika många gånger.
        Console.WriteLine($"Vanligaste temperaturen (förekommer {flestGanger} gånger):");

        for (int temp = lagsta; temp <= hogsta; temp++)
        {
            if (RaknaForekomster(temp) == flestGanger)
            {
                Console.WriteLine($"{temp} grader, följande dagar:");
                SkrivUtDagarMed(temp);
            }
        }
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

    // Räknar hur många dagar som har en viss temperatur.
    private int RaknaForekomster(int temperatur)
    {
        int antal = 0;

        foreach (int temp in _temperaturer)
        {
            if (temp == temperatur)
            {
                antal++;
            }
        }

        return antal;
    }
}