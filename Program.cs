namespace GIK299_L1_h26yahmo;

class Program
{
    static void Main(string[] args)
    {
        // Välkomstmeddelande
        Console.WriteLine("Välkommen till wind chill-kalkylatorn!");
        // Håller programmet igång
        bool fortsatt = true;

        // Visa en meny
        while (fortsatt)
        {
            Console.WriteLine();
            Console.WriteLine("1. Beräkna wind chill");
            Console.WriteLine("2. Avsluta");
            Console.Write("Välj alternativ: ");

            string val = Console.ReadLine();
            switch (val)
            {
                case "1":
                {
                    Console.WriteLine("Nu ska vi beräkna Wind chill!");

                    // Läs in temperaturen
                    Console.Write("Ange temperaturen i Celsius: ");
                    String input = Console.ReadLine();
                    bool giltigTemperatur = double.TryParse(input, out double temperatur);
                    if (!giltigTemperatur)
                    {
                        Console.WriteLine("Fel! Ange en giltig temperatur.");
                        break;
                    }
                    Console.WriteLine($"Du angav {temperatur} grader");
                    // Läs in vindhastigheten
                    Console.Write("Ange vindhastigheten (i km/h eller m/s): ");
                    string vindinput = Console.ReadLine();
                    bool giltigt = double.TryParse(vindinput, out double vindhastighet);
                    if (!giltigt)
                    {
                        Console.WriteLine("Fel! Ange en giltig vindhastighet.");
                        break;
                    }
                    // Fråga vilken enhet vindhastigheten har
                    Console.Write("Är vindhastigheten i km/h eller m/s? ");
                    string enhet = Console.ReadLine();

                    if (enhet == "m/s")
                    {
                        vindhastighet = vindhastighet * 3.6;
                    }

                    Console.WriteLine($"Du angav {vindhastighet} km/h.");
                    // Beräkna hur kallt det känns med vinden
                    // DEBUG: Jag satte en breakpoint vid WCT-beräkningen.
                    // Med Step Over kontrollerade jag att wct blev cirka -17,86 
                    // när temperaturen var -10 och vindhastigheten 20 km/h.
                    //Debuggern hjälpte mig att kontrollera att variablerna hade rätt värden före WCT-beräkningen.
                    double wct = 13.12 + 0.6215 * temperatur
                                 - 11.37 * Math.Pow(vindhastighet, 0.16)
                                 + 0.3965 * temperatur * Math.Pow(vindhastighet, 0.16);
                    // Skriv ut resultatet med en decimal
                    Console.WriteLine($"Wind chill-faktorn är {wct:F1} grader.");
                    if (wct > -25)
                    {
                        Console.WriteLine("Kallt");
                    }
                    else if (wct >= -35)
                    {
                        Console.WriteLine("Mycket kallt");
                    }
                    else if (wct >= -60)
                    {
                        Console.WriteLine("Risk för frostskada");
                    }
                    else
                    {
                        Console.WriteLine("Stor risk för frostskada");
                    }
                        break;
                }

                case "2":
                    Console.WriteLine("Programmet avslutas. Hejdå!");
                    fortsatt = false;
                    break;

                default:
                    Console.WriteLine("Ogiltigt val. Försök igen.");
                    break;
            }
        }
    }
}
        
        
      