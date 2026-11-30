namespace GIK299_L1_h26lnorg
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: Deklarera de variabler du behöver för beräkningen.
            //       Se Del 1 och Tekniska krav i instruktionen.

            // ----------------------------------------------------------------
            // DEL 3 – MENY OCH LOOP
            // TODO: Håll programmet igång med en while-loop som har en bool
            //       som villkor.
            // TODO: Skriv ut menyn och läs in användarens val.
            // TODO: Hantera valet med en switch-sats. Ogiltigt val ska ge ett
            //       felmeddelande och en ny chans.
            // TIPS: Bygg del 1 nedan först. Lägg den sedan under rätt menyval.
            //
            // PUFF: Menyvalet du läser in med ReadLine() är en string, så du
            //       kan jämföra direkt mot text i dina case. Ta bort // på raderna
            //       nedan och bygg vidare med de delar som saknas.
            //
            // switch (choice)
            // {
            //     case "1":
            //         // Här ska din beräkning från del 1 (och del 4) köras
            //         break;
            //
            //     // Vilket case behövs för att avsluta? Vad ska hända med
            //     // din bool då?
            //
            //     default:
            //         // Vad ska användaren få veta här?
            //         break;
            // }
            // ----------------------------------------------------------------

            // ----------------------------------------------------------------
            // DEL 1 – GRUNDLÄGGANDE BERÄKNING
            // TODO: Be användaren ange temperaturen och läs in den.
            //       Kom ihåg: ReadLine() ger en sträng som måste parsas.
            // TODO: Fråga om vinden anges i km/h eller m/s, och läs in den.
            // TODO: Om vinden är i m/s: räkna om till km/h (m/s · 3,6).
            // TODO: Ogiltig inmatning ska ge ett felmeddelande och en ny chans.

            

            // Deklarerar variabler
            double temperature = 0;
            double windSpeed = 0;
            double windChillTemperature = 0;
            string windSpeedChoice;
            string menuChoice;
            bool runProgram = true;

            // Välkomstmeddelande
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("~~~~~ VÄLKOMMEN TILL ~~~~~\n~ WIND CHILL-KALKYLATOR! ~");
            Console.ResetColor();
            Console.WriteLine();

            // En while-loop som håller igång programmet
            while (runProgram)
            {

                // Meny
                Console.WriteLine("Vill du:");
                Console.WriteLine("1. Beräkna wind chill-faktor");
                Console.WriteLine("2. Avsluta");
                Console.Write("Välj: ");
                menuChoice = Console.ReadLine();
                Console.WriteLine();

                // En switch-sats som hanterar meny-valet
                switch (menuChoice)
                {
                    // Om användaren väljer "1" körs programmet
                    case "1":

                        // Input - hämtar värde från användaren
                        Console.Write("Skriv in temperatur i °C: ");
                        temperature = Convert.ToDouble(Console.ReadLine());

                        Console.Write("Vindhastighet i km/h (1) eller m/s (2)? ");
                        windSpeedChoice = Console.ReadLine();

                        // Om användaren skriver något annat än 1 och 2
                        while (windSpeedChoice != "1" && windSpeedChoice != "2")
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Du måste välja 1 eller 2. ");
                            Console.ResetColor();
                            Console.Write("Försök igen: ");
                            windSpeedChoice = Console.ReadLine();
                        }

                        // Om användaren skriver siffran 1
                        if (windSpeedChoice == "1")
                        {
                            Console.Write("Skriv in vindhastighet i km/h: ");
                            windSpeed = Convert.ToDouble(Console.ReadLine());
                        }

                        // Om användaren skriver siffran 2
                        else if (windSpeedChoice == "2")
                        {
                            Console.Write("Skriv in vindhastighet i m/s: ");
                            windSpeed = Convert.ToDouble(Console.ReadLine()) * 3.6; // Räknar om m/s till km/h
                        }

                        // Deklarerar en variabel och beräknar vindhastighet upphöjt till 0,16
                        double windSpeedPow = Math.Pow(windSpeed, 0.16);

                        // Uträkning wind chill temperature
                        windChillTemperature = 13.12 + 0.6215 * temperature - 11.37 * windSpeedPow + 0.3965 * temperature * windSpeedPow;

                        // Skriver ut wind chill-faktorn med en decimal
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Wind chill-faktorn är " + windChillTemperature.ToString("F1") + " grader.");
                        Console.ResetColor();
                        Console.WriteLine();

                        // Klassificering av WTC-värdet
                        if (windChillTemperature > -25)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkBlue;
                            Console.WriteLine("Kallt! ");
                            Console.ResetColor();
                            Console.WriteLine("Ta med dig vantar. :)");
                            Console.WriteLine();
                        }

                        else if (windChillTemperature < 24 && windChillTemperature >= -35 )
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine("Mycket kallt! ");
                            Console.ResetColor();
                            Console.WriteLine("Kom ihåg understället. :)");
                            Console.WriteLine();
                        }

                        else if (windChillTemperature < -35 && windChillTemperature >= -60  )
                        {
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine("Risk för frostskada! ");
                            Console.ResetColor();
                            Console.WriteLine("Stanna hemma och drick varm choklad istället. :) ");
                            Console.WriteLine();
                        }

                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("Stor risk för frostskada!! ");
                            Console.ResetColor();
                            Console.WriteLine("Håll dig hemma och värm dig framför brasan. :)");
                            Console.WriteLine();
                        }
                        break;

                    // Om användaren väljer "2" avslutas programmet
                    case "2":
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.WriteLine("Tack för att du använde Wind Chill-Kalkylatorn!\nHej då!");
                        Console.ResetColor();
                        Console.WriteLine();
                        runProgram = false;
                        break;

                    // Om användaren skriver något annat så kommer ett felmeddelande upp
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Ogiltigt val.");
                        Console.ResetColor();
                        Console.WriteLine();
                        break;
                }
            }


            // ----------------------------------------------------------------

            // DEBUG (del 2):
            // Breakpoint satt på raden där WCT beräknas.
            // Testvärden: temperature = -5, windSpeed = 7 m/s
            // Locals före F10: temperature = -5, windSpeed = 25.2 km/h, windChillTemperature = 0
            // Locals efter F10: temperature = -5, windSpeed = 25.2 km/h, windChillTemperature = -12.363717416451326
            // Reflektion: Jag såg först att windChillTemperature var 0. Efter uträkningen såg jag svaret med 
            // 15 decimaler. Jag såg även att variabeln konverterades till en string och skrevs ut med en decimal.
            // Jag såg också att m/s redan omvandlats till km/h innan uträkningen för WCT gjordes.
            // TODO: Beräkna WCT enligt formeln i instruktionen.

            // TODO: Skriv ut WCT i en begriplig mening med en decimal.

            // ----------------------------------------------------------------
            // DEL 4 – KLASSIFICERING
            // TODO: Skriv ut var på skalan WCT hamnar med en if-else-kedja:
            //       Kallt / Mycket kallt / Risk för frostskada /
            //       Stor risk för frostskada. Tänk på ordningen!
            // ----------------------------------------------------------------

        }
    }
}
