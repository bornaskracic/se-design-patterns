using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryMethod
{
    internal class JsonRepository : Repository
    {
        public string Filepath;

        public JsonRepository(string filepath)
        {
            Filepath = filepath;
        }

        public void Read()
        {
            Console.WriteLine("reading from json file");
        }

        public void Save()
        {
            Console.WriteLine("saving to json file");
        }
    }
}
