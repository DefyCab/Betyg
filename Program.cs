using System;

namespace Betyg
{
    public class Program
    {
        static void Main()
        {

        // Här har jag skapat en array med namn "ämnen" som innehåller 14 olika värden
            string[] ämnen = {"Matematik", "Engelska", "Fysik", "Hemkunskap", "Idrott", "Slöjd",
             "Biologi", "Historia", "Religion", "Naturkunskap", "Kemi", "Teknik", "Svenska", "Moderna Språk"};
            int[] poäng = new int[14];
            char[] betyg = { 'A', 'B', 'C', 'D', 'E', 'F' };
            char[] elevBetyg = new char[14];
            //string[] betyg = { "A", "B", "C", "D", "E", "F" };

        // Här anropar jag funktionen LäsPoäng med en for-loop. För varje iteration så lagras ett betygsvärde i arrayen "poäng".
            for (int i = 0; i < 14; i++)
            {
                poäng[i] = LäsPoäng(ämnen[i]);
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

            for (int i = 0; i < 14; i++)
            {
                if (poäng[i] == 100)
                {
                    elevBetyg[i] = betyg[0];
                    Console.WriteLine(elevBetyg[i]);
                }
                else if (poäng[i] == 90)
                {
                    elevBetyg[i] = betyg[1];
                    Console.WriteLine(elevBetyg[i]);
                }
                else if (poäng[i] == 80)
                {
                    elevBetyg[i] = betyg[2];
                    Console.WriteLine(elevBetyg[i]);
                }
                else if (poäng[i] == 70)
                {
                    elevBetyg[i] = betyg[3];
                    Console.WriteLine(elevBetyg[i]);
                }
                else if (poäng[i] == 60)
                {
                    elevBetyg[i] = betyg[4];
                    Console.WriteLine(elevBetyg[i]);
                }
                else if (poäng[i] == 50)
                {
                    elevBetyg[i] = betyg[5];
                    Console.WriteLine(elevBetyg[i]);
                }
                else
                {
                    Console.WriteLine("Felaktigt värde");
                }
            }

            for (int i = 0; i < 14; i++)
            {
                // Console.WriteLine(elevBetyg[i]);
            }
        }
    }
}