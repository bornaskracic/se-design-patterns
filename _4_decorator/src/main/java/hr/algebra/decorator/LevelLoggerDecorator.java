package hr.algebra.decorator;

public class LevelLoggerDecorator extends BaseLoggerDecorator {

    private final String level;

    public LevelLoggerDecorator(Logger logger, String level) {
        super(logger);
        this.level = level;
    }

    @Override
    public void log(String message) {
        System.out.printf("%s ", level);
        super.log(message);
    }
}
