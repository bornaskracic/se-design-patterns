using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator
{
    internal class LevelLoggerDecorator : BaseLoggerDecorator
    {
        private string level;
        public LevelLoggerDecorator(ILogger wrapped, string level) : base(wrapped)
        {
            this.level = level;
        }

        public override void Log(string message)
        {
            Console.Write($"{level}: ");
            wrapped.Log(message);
        }
    }
}
