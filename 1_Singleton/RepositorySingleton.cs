using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singleton
{
    internal class RepositorySingleton
    {
        private static RepositorySingleton instance;

        private RepositorySingleton()
        {
            // can have some more logic here...
        }

        public static RepositorySingleton GetInstance()
        {
            if (instance is null)
            {
                instance = new RepositorySingleton();
            }

            return instance;
        }

        public void Read()
        {
            Console.WriteLine("Reading something...");
        }

        public void Save()
        {
            Console.WriteLine("Saving....");
        }
    }
}
