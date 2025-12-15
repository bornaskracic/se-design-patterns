package hr.algebra;

import hr.algebra.factory.JsonRepositoryFactory;
import hr.algebra.factory.RepositoryFactory;
import hr.algebra.repository.Repository;

public class Main {
    public static void main(String[] args) {

        RepositoryFactory factory = new JsonRepositoryFactory("path/to/file.json");
        //
        // I can easily switch to other implementation of repository by creating new factory
        //
        // RepositoryFactory factory = new SqlRepositoryFactory("Host=localhost;Port=5432;");
        //
        // Rest of my user code depends on Repository, not on the specific implementation
        //
        Repository repository = factory.create();

        repository.read();
    }
}