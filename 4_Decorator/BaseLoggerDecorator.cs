using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator
{
    internal class BaseLoggerDecorator : ILogger
    {
        protected ILogger wrapped;

        public BaseLoggerDecorator(ILogger wrapped)
        {
            this.wrapped = wrapped;
        }

        public virtual void Log(string message)
        {
            wrapped.Log(message);
        }
    }
}
