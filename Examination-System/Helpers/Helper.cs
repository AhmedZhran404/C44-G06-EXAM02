using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System.Helpers
{
    static class Helper
    {
        public static void PrintTitle(string title)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("==================================================");
            Console.WriteLine($" {title.ToUpper()} ");
            Console.WriteLine("==================================================");
            Console.ResetColor();
        }

        public static void PrintSuccess(string description)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($">>> {description.ToUpper()} <<<");
            Console.ResetColor();
        }

        public static void PrintChoicesSection(string title = "Choices Of Question")
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("-----------------------------");
            Console.WriteLine($"   {title.ToUpper()}");
            Console.WriteLine("-----------------------------");
            Console.ResetColor();
        }

        public static void PrintError(string description)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"{description}");
            Console.ResetColor();
        }

        public static void PrintStarting(string description)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n--- {description} ---\n");
            Console.ResetColor();
        }

        public static void PrintInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
