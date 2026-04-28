using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mkr2
{
    // Originator
    public class Conversation
    {
        private string state;

        public Conversation()
        {
            state = "";
        }

        // Додати слово, введене користувачем
        public void Speak(string word)
        {
            if (state == "")
                state = word;
            else
                state += " " + word;

            Console.WriteLine($"Сказано: {word} | Повна розмова: \"{state}\"");
        }

        public ConversationMemento Save()
        {
            return new ConversationMemento(state);
        }

        public void Restore(ConversationMemento memento)
        {
            state = memento.GetState();
            Console.WriteLine($"Повернення до: \"{state}\"");
        }

        public string GetCurrentState()
        {
            return string.IsNullOrEmpty(state) ? "(порожньо)" : state;
        }
    }
}
