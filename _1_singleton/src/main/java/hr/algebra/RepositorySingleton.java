package hr.algebra;

public class RepositorySingleton {
    private static RepositorySingleton instance;

    private RepositorySingleton() {
        // can have some more logic here...
    }

    public static RepositorySingleton getInstance() {
        if(instance == null) {
            instance = new RepositorySingleton();
        }

        return instance;
    }

    public void save() {
        System.out.println("saving...");
    }

    public void read() {
        System.out.println("reading...");
    }
}
