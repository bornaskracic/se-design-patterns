using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator
{
    internal class TimestampLoggerDecorator : BaseLoggerDecorator
    {
        private string format;
        public TimestampLoggerDecorator(ILogger wrapped, string format) : base(wrapped)
        {
            this.format = format;
        }

        public override void Log(string message)
        {
            string formattedTime = DateTime.Now.ToString(@$"{format}");
            Console.Write($"{formattedTime}: ");
            wrapped.Log(message);
        }
    }
}
