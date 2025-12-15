package hr.algebra.factory;

import hr.algebra.repository.Repository;
import hr.algebra.repository.SqlRepository;

public class SqlRepositoryFactory extends RepositoryFactory {

    private final String connectionString;

    public SqlRepositoryFactory(String connectionString) {
        this.connectionString = connectionString;
    }

    @Override
    public Repository create() {
        return new SqlRepository(this.connectionString);
    }
}
