using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjectionDP
{
    internal interface IMessageSender
    {
        void SendMessage(string message);
    }
}
