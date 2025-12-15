package hr.algebra;

import hr.algebra.decorator.Logger;

public class BaseLogger implements Logger {
    @Override
    public void log(String message) {
        System.out.println(message);
    }
}
