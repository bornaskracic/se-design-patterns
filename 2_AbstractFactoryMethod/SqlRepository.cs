namespace AbstractFactoryMethod
{
    internal class SqlRepository : Repository
    {
        public string ConnectionString;

        public SqlRepository(string connectionString)
        {
            ConnectionString = connectionString;
        }

        public void Read()
        {
            Console.WriteLine("reading from sql source");
        }

        public void Save()
        {
            Console.WriteLine("saving to sql source");
        }
    }
}
