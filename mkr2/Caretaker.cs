using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mkr2
{
    // Caretaker
    public class Caretaker
    {
        private readonly Conversation originator;
        private readonly Stack<ConversationMemento> history;

        public Caretaker(Conversation originator)
        {
            this.originator = originator;
            history = new Stack<ConversationMemento>();
        }

        // Додати слово
        public void AddWord(string word)
        {
            history.Push(originator.Save());
            originator.Speak(word);
        }

        // Скасувати останнє слово
        public void Undo()
        {
            if (history.Count > 0)
            {
                ConversationMemento m = history.Pop();
                originator.Restore(m);
            }
            else
            {
                Console.WriteLine("Немає історії для повернення!");
            }
        }

        // Повернутися на N слів назад
        public void Undo(int steps)
        {
            for (int i = 0; i < steps; i++)
            {
                if (history.Count == 0)
                {
                    Console.WriteLine($"Недостатньо історії: повернуто лише на {i} кроків");
                    break;
                }
                ConversationMemento m = history.Pop();
                originator.Restore(m);
            }
        }

        public void ShowHistoryCount()
        {
            Console.WriteLine($"Збережено станів: {history.Count}");
        }
    }
}
