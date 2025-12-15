using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryMethod
{
    internal class SqlRepositoryFactory : RepositoryFactory
    {
        public SqlRepositoryFactory(string connectionString)
        {
            ConnectionString = connectionString;
        }

        public string ConnectionString { get; set; }

        public override Repository Create()
        {
            SqlRepository repo = new(ConnectionString);
            return repo;
        }
    }
}
