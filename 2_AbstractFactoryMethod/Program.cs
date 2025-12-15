using AbstractFactoryMethod;

Repository repository;

//RepositoryFactory repositoryFactory = new JsonRepositoryFactory("/something/path.json");
RepositoryFactory repositoryFactory = new SqlRepositoryFactory("Host=;Port=;");

repository = repositoryFactory.Create();
// e.g. we can now save something
repository.Save();
