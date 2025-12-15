using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryMethod
{
    internal interface Repository
    {
        void Save();
        void Read();
    }
}
