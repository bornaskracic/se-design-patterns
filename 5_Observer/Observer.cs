using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5_Observer
{
    internal class Observer
    {
        private List<INotificationHandler> notificationHandlers;

        public Observer()
        {
            notificationHandlers = new List<INotificationHandler>();
        }

        public void AddHandler(INotificationHandler handler)
        {
            notificationHandlers.Add(handler);
        }

        public void RemoveHandler(INotificationHandler handler)
        {
            notificationHandlers.Remove(handler);
        }

        public void MainLogic()
        {
            // we continously check for updates on the service
            // when there is an update, data is stored in the message
            // then we notify the concerned subscribers (handlers)

            while(true)
            {
                string message = "Hello!";

                foreach(INotificationHandler handler in notificationHandlers)
                {
                    handler.Handle(message);
                }
               
                Thread.Sleep(500); 
            }
        }
    }
}
