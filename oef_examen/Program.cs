// Oefenen voor het examen informatica wetenschappen op 07/12/2026
// Automatische aanvulling staat uit dus alles werdt zelf getyped
// Alle vragen staan in vragen.txt


using System.Reflection.Metadata.Ecma335;

internal class Program
{
    //OEFENING FUNCTIES EN OVERBELASTING
    /*
    static void kwadraat(double getal)
    {
        double kwadraat = getal * getal;
        Console.WriteLine($"Het kwadraat van je getal is {kwadraat}.");
    }
    */
    //Grote OEFENING 1
    /*
     static double Berekengemiddelde(List<double> getallen)
     {
         double gemiddelde = 0;
         foreach (double getal in getallen)
         {
             gemiddelde += getal;
         }
         gemiddelde /= getallen.Count;
         return gemiddelde;
     }
    */
    //Grote OEFENING 2
    /*
    static string BepaalWeerType(double temp)
    {
        if (temp < 0)
        {
            return "Vriesweer";
        }
        else if (temp <= 15) // Alles van 0 t.e.m. 15
        {
            return "Fris";
        }
        else if (temp <= 25) // Alles boven 15 t.e.m. 25
        {
            return "Aangenaam";
        }
        else if (temp <= 60) // Alles boven 25 t.e.m. 60
        {
            return "Warm";
        }
        else
        {
            return "Dodelijk spring in water";
        }
    }

    static void Toonoverzicht(double[] temperaturen)
    {
        Console.WriteLine("\n--- Weeroverzicht ---");
        for (int i = 0; i < temperaturen.Length; i++)
        {
            string weerType = BepaalWeerType(temperaturen[i]);
            Console.WriteLine($"Dag {i + 1}: {temperaturen[i]} °C -> {weerType}");
        }
    }
    */
    static void Main(string[] args)
    {
        //Eerst een paar kleine oefeningen om de werking van alles terug te krijgen
        //Oefeningen werden gemaakt door mij en gegeven door Gemini


        // OEFENING LIJST KLEINSTE GETAL
        /*
        Console.WriteLine("Hoeveel getallen wil je in een lijst steken?");
        int aantal = Convert.ToInt16(Console.ReadLine());

        Console.WriteLine($"Voer {aantal} getallen in:");
        List<int> Lijst = new List<int>();

        // 1. Getallen inlezen
        for (int i = 0; i < aantal; i++)
        {
            Console.WriteLine($"getal {i + 1} ?");
            int getal = Convert.ToInt16(Console.ReadLine());
            Lijst.Add(getal);
        }

        // 2. Het kleinste getal zoeken in de lijst
        int kleinste = Lijst[0];
        foreach (int getal in Lijst)
        {
            if (getal < kleinste)
            {
                kleinste = getal;
            }
        }

        // 3. Het kleinste getal EENMALIG verwijderen uit de lijst
        Lijst.Remove(kleinste);
        Console.WriteLine($"\nHet kleinste getal ({kleinste}) is verwijderd uit de lijst.");

        // 4. De overgebleven lijst netjes printen
        Console.WriteLine("Overgebleven getallen in de lijst:");
        foreach (int getal in Lijst)
        {
            Console.WriteLine(getal);
        }
        */
        // OEFENING BEREKENEN MET .MATH
        /*
        Console.WriteLine("Geef a,b en c voor je discriminants formule op te lossen");
        Console.WriteLine("Geef a in");
        float a = Convert.ToSingle(Console.ReadLine());
        Console.WriteLine("Geef b in");
        float b = Convert.ToSingle(Console.ReadLine());
        Console.WriteLine("Geef c in");
        float c = Convert.ToSingle(Console.ReadLine());

        float wortel1 = 0;
        float wortel2 = 0;
        try
        {
            float discriminant = (float)Math.Pow(b, 2) - 4 * (a * c);

            if (discriminant < 0)
            {
                Console.WriteLine("Discriminant is kleiner dan 0");
            }
            else
            {
                wortel1 = (float)(-b + Math.Sqrt(discriminant)) / (2 * a);
                wortel2 = (float)(-b - Math.Sqrt(discriminant)) / (2 * a);
                if (wortel1 != wortel2)
                {
                    Console.WriteLine($"X1 = {wortel1}");
                    Console.WriteLine($"X2 = {wortel2}");
                }
                else
                {
                    Console.WriteLine($"X1 = X2 = {wortel1}");
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("Er ging iets mis: " + e.Message);
        }
        */
        // OEFENING RAY MAKEN EN AFPRINTEN
        /*
        int[,] matrix = new int[4, 4] {
        {1, 2, 3, 4},
        {5, 6, 7, 8},
        {9, 10, 11 , 12},
        {13, 14, 15, 16 }
        };

        for (int rij = 0; rij < 4; rij++)
        {
            for (int kolom = 0; kolom < 4; kolom++)
            {
                Console.Write(matrix[rij, kolom] + " ");
            }
            Console.WriteLine();
        }
        */
        // OEFENING FUNCTIES EN OVERBELASTING
        /*
        Console.WriteLine("Welk getal wil je kwadrateren?");
        double getal = Convert.ToInt16(Console.ReadLine());
        kwadraat(getal);
        */


        //Nu een paar grote oefeningen om de verschillende functies,lijsten,arrays en al de rest te combineren zoals op toetsen.
        //Opnieuw gemaakt door mij, hulp gevraagd aan Gemini waar nodig en gegeven door Gemini.

        //Grote OEFENING 1
        /*
        Console.WriteLine("Hoeveel getallen wil je invoeren?");
        int aantal = Convert.ToInt16(Console.ReadLine());
        List<double> getallen = new List<double>();
        for (int i = 0; i < aantal; i++)
        {
            try
            {
                Console.WriteLine("Voer hier je getal in");
                getallen.Add(Convert.ToDouble(Console.ReadLine()));
            }
            catch (FormatException)
            {
                Console.WriteLine("Je invoer was geen getal.");
                i--;
            }
        }
        Console.WriteLine($"Het gemiddelde van de getallen in je lijst is {Berekengemiddelde(getallen)}");
        double grootstse = 0;
        foreach (double getal in getallen)
        {
            if (getal > grootstse)
            {
                grootstse =getal;
            }
        }
        Console.WriteLine($"En het grootse getal in je lijst is {grootstse}");
        */
        //Grote OEFENING 2
        /*
        double[] temperaturen = new double[5];
        for (int i = 0; i < 5; i++)
        {
            try
            {
                Console.WriteLine($"wat was de temperatuur op dag {i + 1}");
                temperaturen[i] = Convert.ToDouble(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Je invoer was geen geldige temperatuur.");
                i--;
            }
        }
        Toonoverzicht(temperaturen);
        */
    }
}