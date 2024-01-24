using System;

namespace Betyg
{
    public class Program
    {
        static void Main()
        {

            // Här har jag skapat en array med namn "ämnen" som innehåller 14 olika värden
            // Vs-code vill byta ut {} till [] runt arrayen så jag ändrar det.
            string[] ämnen = ["Matematik", "Engelska", "Fysik", "Hemkunskap", "Idrott", "Slöjd",
             "Biologi", "Historia", "Religion", "Naturkunskap", "Kemi", "Teknik", "Svenska", "Moderna Språk"];
            int[] poäng = new int[14];
            char[] betyg = [ 'A', 'B', 'C', 'D', 'E', 'F' ];
            char[] elevBetyg = new char[14];
            //string[] betyg = { "A", "B", "C", "D", "E", "F" };

            // Här anropar jag funktionen LäsPoäng med en for-loop. För varje iteration så lagras ett betygsvärde i arrayen "poäng".
            for (int i = 0; i < 14; i++)
            {
                poäng[i] = LäsPoäng(ämnen[i]);
            }
            for (int i = 0; i < 14; i++)
            {
                elevBetyg[i] = BetygSiffra(poäng[i]);
            }

            Console.WriteLine("Du har fyllt i dina betygspoäng. Du har nu två val:\n");
            Console.WriteLine("Skriv ut en lista med dina betyg (1)\nSe statistik om dina betyg(2)");
            Console.WriteLine("\nGör ditt val: ");
            int anvandarVal = Convert.ToInt32(Console.ReadLine());

            if (anvandarVal == 1)
            {
                SkrivUtBetyg(ämnen, elevBetyg);
            }
            else if (anvandarVal == 2)
            {
                Statistik(elevBetyg);
            }
            else
            {
                Console.WriteLine("Du har gjort ett ogiltigt val och programmet avslutas.");
            }

            // Här är metoden SkriUtBetyg som tar emot en array med ämnen och en array med betygsiffra som är konverterad
            // från användarens inmatning och sparad i ordning 0-13(14 st). Här paras varje inmatning ihop med respektive ämne och visar betyget i siffror.        
            static void SkrivUtBetyg(string[] ämnen, char[] elevBetyg)
            {

                Console.WriteLine("Dina betyg:\n");

                for (int i = 0; i < 14; i++)
                {
                    Console.WriteLine(ämnen[i] + "   " + elevBetyg[i]);
                }
            }

            // Här är den lokala metoden "LäsPoäng" som ber användaren skriva in betygsdpoängen i respektive ämne. Funktionen eller metoden
            // tar in ett värde som är en sträng och returnerar en variabel int.
            static int LäsPoäng(string ämnen)
            {

                // Jag deklarerar här en lokal variabel poäng som inte är samma som "poäng" i Main().
                int poäng;
                Console.WriteLine("Skriv din betygspoäng för ämnet: ");
                Console.WriteLine(ämnen);
                poäng = Convert.ToInt32(Console.ReadLine());

                return poäng;
            }

            static char BetygSiffra(int poäng)
            {
                char[] betyg = { 'A', 'B', 'C', 'D', 'E', 'F' };

                if (poäng == 100)
                {
                    return betyg[0];
                }
                else if (poäng == 90)
                {
                    return betyg[1];
                }
                else if (poäng == 80)
                {
                    return betyg[2];
                }
                else if (poäng == 70)
                {
                    return betyg[3];
                }
                else if (poäng == 60)
                {
                    return betyg[4];
                }
                else if (poäng == 50)
                {
                    return betyg[5];
                }
                else
                {
                    // Vid felaktig inmatning returneras bokstaven "X". Kanske är det bättre med en varning eller att programmet avslutas då.
                    // Statistiken blir nämligen fel. TODO felhantering inmatning.
                    return 'X';
                }
            }

            // Statistik metoden använder en forEach loop som adderar värdet 1 till respektive position i antalBetyg arrayen.
            // Antal betyg är då lätt att skriva ut genom att anropa repsektive position i arrayen.
            // Den totala betygspoängen sparas i en variabel och adderas under varje iteration.

            static void Statistik(char[] elevBetyg)
            {
                Console.WriteLine();
                int[] antalBetyg = new int[6];
                int totalBetygsPoäng = 0;

                foreach (char betyg in elevBetyg)
                {
                    if (betyg == 'A')
                    {
                        antalBetyg[0] += 1;
                        totalBetygsPoäng += 100;
                    }
                    else if (betyg == 'B')
                    {
                        antalBetyg[1] += 1;
                        totalBetygsPoäng += 90;
                    }
                    else if (betyg == 'C')
                    {
                        antalBetyg[2] += 1;
                        totalBetygsPoäng += 80;
                    }
                    else if (betyg == 'D')
                    {
                        antalBetyg[3] += 1;
                        totalBetygsPoäng += 70;
                    }
                    else if (betyg == 'E')
                    {
                        antalBetyg[4] += 1;
                        totalBetygsPoäng += 60;
                    }
                    else if (betyg == 'F')
                    {
                        antalBetyg[5] += 1;
                        totalBetygsPoäng += 50;
                    }
                }

                // Resultatet skrivs ut på skärmen genom en for loop som använder en lokal variabel för att printa ut betygssiffran.

                for (int i = 0; i < 6; i++)
                {
                    char[] betyg = ['A', 'B', 'C', 'D', 'E', 'F'];
                    Console.WriteLine("Du har " + antalBetyg[i] + " st " + betyg[i]);
                }
                    Console.WriteLine("\nDin totala betygspoäng är: " + totalBetygsPoäng);
            }

            Console.WriteLine("\nTack för att du använde programmet Betygsappen!\n");
        }
    }

// Slutkommentar: Det var väldigt roligt att skriva det här programmet! Jag har tidigare programmerat en del i JavaScript. 
// Syntaxen är lik men inte identisk, men nu i tredje uppgiften börjar jag få kläm på hur man använder metoder (elelr funktioner) vilket
// är grunden i JavaScript (att skriva egna funktioner). Arrayer har jag arbetat ganska mycket med och tycker det är roligt att jobba med data.

// Jag avänder mig av git så jag kan gå fram och tillbaka i koden genom verisionhistorik. Det gör det enklare om man vill exprimentera och sen 
// börja om. Git reset --hard HEAD är ett populärt kommando för min del!

// Jag är fortfarande lite osäker på vad som egentligen menas med Pseudocode så tar gärna emot feedback där.

// Love Bellinder, den 24 januari 2023.
}