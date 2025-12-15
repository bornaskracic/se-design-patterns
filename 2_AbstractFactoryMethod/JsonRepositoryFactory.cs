using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryMethod
{
    internal class JsonRepositoryFactory : RepositoryFactory
    {
        public string JsonFilePath { get; set; }
        public JsonRepositoryFactory(string jsonFilePath) 
        {
            JsonFilePath = jsonFilePath;
        }

        public override Repository Create()
        {
            JsonRepository repo = new(JsonFilePath);
            return repo;
        }
    }
}
