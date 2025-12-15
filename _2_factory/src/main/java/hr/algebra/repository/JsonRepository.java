package hr.algebra.repository;

public class JsonRepository implements Repository {

    private final String filePath;

    public JsonRepository(String filePath) {
        this.filePath = filePath;
    }

    @Override
    public void save() {
        System.out.println("saving to json repository...");
    }

    @Override
    public void read() {
        System.out.println("reading from json repository");
    }
}
