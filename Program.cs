using ConLeaderBoard.Models;
using System.Security.Cryptography.X509Certificates;

namespace ConLeaderBoard
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LeaderBoard flipper = new LeaderBoard(12);
            Console.WriteLine("\tLEADERBOARD");
            flipper.AddResult("Kiss Béla", 145);
            flipper.AddResult("Mákos Álmos", 167);
            flipper.AddResult("Tépett Béla", 34);
            
            flipper.AddResult("Szabó Éva", 145);
            flipper.AddResult("Best Ádám", 210);
            
            flipper.AddResult("Marok Csilla", 145);
            //flipper.AddResult("Nagy Márta", 210);
            //flipper.AddResult("Sas Péter", 98);

            //flipper.AddResult("1", 105);
            //flipper.AddResult("2", 105);
            //flipper.AddResult("3", 105);
            //flipper.AddResult("4", 105);
            //flipper.AddResult("5", 105);
            //flipper.RemoveResult("Nagy Márta");


            string[] menu = {
                "Leaderboad kiiratása",
                "Új eredmény felvétele",
                "Eredmény törlése",
                "Leaderboard törlése",
                "",
                ""
            };

            for (int i = 0; i < menu.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write( i + 1);
                Console.ResetColor();
                Console.WriteLine($"  {menu[i]}");
            }
            Console.WriteLine("  " + new string('-', 49));
            Console.Write("  Válasszon menüpontot: ");


            string valasztas = Console.ReadLine();

            bool kilpes = false;
            while (!kilpes)
            {
                switch (valasztas)
                {
                    case "1":
                        flipper.GetBoard();
                        break;
                    case "2":
                        Console.WriteLine("Írja be a nevét:");
                        string name = Console.ReadLine();
                        Console.WriteLine("Írja be a pontszámát:");
                        int points = int.Parse(Console.ReadLine());
                        flipper.AddResult(name, points);
                        break;
                    case "3":
                        Console.WriteLine("Adja meg a törörni kívánt nevet");
                        name = Console.ReadLine();
                        flipper.RemoveResult(name);
                        break;
                    case "4":

                        break;
                    case "5":

                        break;
                    case "6":

                        break;
                    default:
                        Console.WriteLine("  Érvénytelen menüpont!");
                        ExitToMenu();
                        break;
                }
            }






            foreach (var item in flipper.GetBoard())
            {
                Console.WriteLine(item);
            }

            static void ExitToMenu()
            {
                Console.WriteLine("\n  Nyomjon meg egy billentyűt a visszalépéshez...");
                Console.ReadKey();
                Console.Clear();
            }

           

        }

    }
}
