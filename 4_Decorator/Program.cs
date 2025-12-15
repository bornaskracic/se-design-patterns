using Decorator;

BaseLogger baseLogger = new();

baseLogger.Log("test123");

var debugLogger = new LevelLoggerDecorator(baseLogger, "DEBUG");

debugLogger.Log("this should be debug level");

//var logger = new TimestampLoggerDecorator(debugLogger, "dd\\:hh\\:mm");

var logger = new TimestampLoggerDecorator(
    new LevelLoggerDecorator(
        new BaseLogger(), "WARN")
    , "dd\\:hh\\:mm");

logger.Log("this should be nice");