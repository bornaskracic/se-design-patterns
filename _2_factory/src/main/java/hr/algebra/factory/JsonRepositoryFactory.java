package hr.algebra.factory;

import hr.algebra.repository.JsonRepository;
import hr.algebra.repository.Repository;

public class JsonRepositoryFactory extends RepositoryFactory {

    private final String filePath;

    public JsonRepositoryFactory(String filePath) {
        this.filePath = filePath;
    }

    @Override
    public Repository create() {
        return new JsonRepository(this.filePath);
    }
}
