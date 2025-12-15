using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5_Observer
{
    internal class PushNotificationHandler : INotificationHandler
    {
        public string WebHookUrl {  get; set; } 

        public PushNotificationHandler(string webHookUrl)
        {
            WebHookUrl = webHookUrl;
        }

        public void Handle(string message)
        {
            Console.WriteLine($"sending message to webhook: {WebHookUrl}");
        }
    }
}
