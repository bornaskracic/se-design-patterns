using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5_Observer
{
    internal class EmailNotificationHandler : INotificationHandler
    {
        public string IMAPServer { get; set; }

        public EmailNotificationHandler(string iMAPServer)
        {
            IMAPServer = iMAPServer;
        }

        public void Handle(string message)
        {
            Console.WriteLine($"sending email message: {message} -> imap server: {IMAPServer}");
        }
    }
}
