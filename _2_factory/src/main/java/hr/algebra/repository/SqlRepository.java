package hr.algebra.repository;

public class SqlRepository implements Repository {

    private final String connectionString;

    public SqlRepository(String connectionString) {
        this.connectionString = connectionString;
    }

    @Override
    public void save() {
        System.out.println("saving to sql repository");
    }

    @Override
    public void read() {
        System.out.println("reading from sql repository");
    }
}
