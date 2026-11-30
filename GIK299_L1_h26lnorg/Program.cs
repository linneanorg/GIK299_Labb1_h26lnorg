namespace GIK299_L1_h26lnorg
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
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

                        // Input - hämtar temperatur från användaren
                        Console.Write("Skriv in temperatur i °C: ");

                        // Om användaren skriver något som inte kan omvandlas till en double
                        // skrivs felmeddelande ut och användaren får prova igen
                        while (!double.TryParse(Console.ReadLine(), out temperature))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Du måste skriva siffror, försök igen!" );
                            Console.ResetColor();
                            Console.Write("Skriv in temperatur i °C: ");
                        }

                        // Hämtar in vindhastighet i km/h eller m/s från användaren
                        Console.WriteLine();
                        Console.Write("Vindhastighet i km/h (1) eller m/s (2)? ");
                        windSpeedChoice = Console.ReadLine();

                        // Om användaren skriver något annat än 1 och 2 skrivs ett felmeddelande ut
                        // och användaren får prova igen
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

                            // Om användaren skriver något som inte kan omvandlas till en double
                            // eller skriver in en negativ vindhastighet skrivs felmeddelande ut
                            // och användaren får prova igen
                            while (!double.TryParse(Console.ReadLine(), out windSpeed) || windSpeed < 0)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Ogiltig inmatning, försök igen!"); 
                                Console.ResetColor();
                                Console.Write("Skriv in vindhastighet i km/h: ");
                            }
                        }

                        // Om användaren skriver siffran 2
                        else if (windSpeedChoice == "2")
                        {
                            Console.Write("Skriv in vindhastighet i m/s: ");

                            // Om användaren skriver något som inte kan omvandlas till en double
                            // eller skriver in en negativ vindhastighet skrivs felmeddelande ut
                            // och användaren får prova igen
                            while (!double.TryParse(Console.ReadLine(), out windSpeed) || windSpeed < 0)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Ogiltig inmatning, försök igen!");
                                Console.ResetColor();
                                Console.Write("Skriv in vindhastighet i m/s: ");
                            }

                            // Räknar om m/s till km/h
                            windSpeed = windSpeed * 3.6;
                        }

                        // Deklarerar en variabel och beräknar vindhastighet upphöjt till 0,16
                        double windSpeedPow = Math.Pow(windSpeed, 0.16);

                        // Uträkning wind chill temperature
                        windChillTemperature = 13.12 + 0.6215 * temperature - 11.37 * windSpeedPow + 0.3965 * temperature * windSpeedPow;

                        // Skriver ut wind chill-faktorn med en decimal
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\tWind chill-faktorn är " + windChillTemperature.ToString("F1") + " grader.");
                        Console.ResetColor();
                        Console.WriteLine();

                        // Klassificering av WCT-värdet

                        // Om värdet är högre än -25 grader
                        if (windChillTemperature > -25)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkBlue;
                            Console.WriteLine("\tKallt! ");
                            Console.ResetColor();
                            Console.WriteLine("\tTa med dig vantar. :)");
                            Console.WriteLine();
                        }

                        // Om värdet är -25 grader till och med -35 grader
                        else if (windChillTemperature <= -25 && windChillTemperature >= -35 )
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine("\tMycket kallt! ");
                            Console.ResetColor();
                            Console.WriteLine("\tKom ihåg understället. :)");
                            Console.WriteLine();
                        }

                        // Om värdet är kallare än -35 grader till och med -60 grader
                        else if (windChillTemperature < -35 && windChillTemperature >= -60  )
                        {
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine("\tRisk för frostskada! ");
                            Console.ResetColor();
                            Console.WriteLine("\tStanna hemma och drick varm choklad istället. :) ");
                            Console.WriteLine();
                        }

                        // Om värdet är kallare än -60 grader
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("\tStor risk för frostskada!! ");
                            Console.ResetColor();
                            Console.WriteLine("\tHåll dig hemma och värm dig framför brasan. :)");
                            Console.WriteLine();
                        }
                        break;

                    // Om användaren väljer "2" skrivs ett avslutnigsmeddelande ut och programmet avslutas
                    case "2":
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.WriteLine("\tTack för att du använde Wind Chill-Kalkylatorn!"); 
                        Console.WriteLine("\tHej då! :)");
                        Console.ResetColor();
                        Console.WriteLine();
                        runProgram = false;
                        break;

                    // Om användaren skriver något annat så kommer ett felmeddelande upp
                    // och användaren får prova igen
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Ogiltigt val.");
                        Console.ResetColor();
                        Console.WriteLine();
                        break;
                }
            }

            // ----------------------------------------------------------------
            // DEBUG:
            // Breakpoint satt på raden där WCT beräknas.
            // Testvärden: temperature = -5, windSpeed = 7 m/s
            // Locals före F10: temperature = -5, windSpeed = 25.2 km/h, windChillTemperature = 0
            // Locals efter F10: temperature = -5, windSpeed = 25.2 km/h, windChillTemperature = -12.363717416451326
            // Reflektion: Jag såg först att windChillTemperature var 0. Efter uträkningen såg jag svaret med 
            // 15 decimaler. Jag såg även att variabeln konverterades till en string och skrevs ut med en decimal.
            // Jag såg också att m/s redan omvandlats till km/h innan uträkningen för WCT gjordes.

        }
    }
}
