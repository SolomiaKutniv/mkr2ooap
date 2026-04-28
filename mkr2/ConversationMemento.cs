using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mkr2
{
    public class ConversationMemento
    {
        private readonly string state;

        internal ConversationMemento(string state)
        {
            this.state = state;
        }

        internal string GetState()
        {
            return state;
        }
    }
}
