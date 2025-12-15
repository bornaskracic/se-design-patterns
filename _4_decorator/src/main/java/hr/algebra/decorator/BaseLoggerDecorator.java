package hr.algebra.decorator;

public class BaseLoggerDecorator implements Logger {

    private Logger wrapped;

    public BaseLoggerDecorator(Logger logger) {
        this.wrapped = logger;
    }

    @Override
    public void log(String message) {
        wrapped.log(message);
    }
}
