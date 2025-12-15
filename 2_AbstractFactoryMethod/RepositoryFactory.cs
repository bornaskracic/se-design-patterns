using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryMethod
{
    internal abstract class RepositoryFactory
    {
        public abstract Repository Create();
    }
}
