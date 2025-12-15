package hr.algebra.decorator;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

public class TimestampLoggerDecorator extends BaseLoggerDecorator {

    private DateTimeFormatter formatter;
    public TimestampLoggerDecorator(Logger logger, String format) {
        super(logger);
        this.formatter = DateTimeFormatter.ofPattern(format);
    }

    @Override
    public void log(String message) {
        System.out.printf("%s ", formatter.format(LocalDateTime.now()));
        super.log(message);
    }
}
