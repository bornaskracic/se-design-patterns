package hr.algebra;

import hr.algebra.decorator.LevelLoggerDecorator;
import hr.algebra.decorator.Logger;
import hr.algebra.decorator.TimestampLoggerDecorator;

public class Main {
    public static void main(String[] args) {
        // Logger base = new BaseLogger();
        // Logger logger = new LevelLoggerDecorator(base, "DEBUG");

        Logger logger = new TimestampLoggerDecorator(
                new LevelLoggerDecorator(
                        new BaseLogger(), "WARN"
                        ),
                "yyyy-MM-dd"
                );

        logger.log("test message");
    }
}