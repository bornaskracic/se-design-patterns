using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5_Observer
{
    internal interface INotificationHandler
    {
        void Handle(string message);
    }
}
