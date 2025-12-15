package hr.algebra.factory;

import hr.algebra.repository.Repository;

public abstract class RepositoryFactory {
    public abstract Repository create();
}
