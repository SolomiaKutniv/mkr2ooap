using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mkr2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Conversation conversation = new Conversation();
            Caretaker caretaker = new Caretaker(conversation);

            Console.WriteLine("Симулятор розмови з можливістю повернення назад\n");
            Console.WriteLine("Команди:");
            Console.WriteLine("  введіть слово щоб додати його до розмови");
            Console.WriteLine("  undo - скасувати останнє слово");
            Console.WriteLine("  undo N - скасувати N останніх слів (наприклад, undo 3)");
            Console.WriteLine("  show - показати поточну розмову");
            Console.WriteLine("  history - показати кількість збережених станів");
            Console.WriteLine("  exit - вихід\n");

            while (true)
            {
                Console.Write("\n> ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                if (input.ToLower() == "exit")
                {
                    break;
                }
                else if (input.ToLower() == "show")
                {
                    Console.WriteLine($"Поточна розмова: \"{conversation.GetCurrentState()}\"");
                }
                else if (input.ToLower() == "history")
                {
                    caretaker.ShowHistoryCount();
                }
                else if (input.ToLower().StartsWith("undo"))
                {
                    var parts = input.Split(' ');
                    if (parts.Length > 1 && int.TryParse(parts[1], out int steps))
                    {
                        caretaker.Undo(steps);
                    }
                    else
                    {
                        caretaker.Undo();
                    }
                }
                else
                {
                    caretaker.AddWord(input);
                }
            }
        }
    }
}
