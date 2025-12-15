package hr.algebra.observer;

public class EmailSubscriber implements Subscriber {

    private final String imapUrl;

    public EmailSubscriber(String imapUrl) {
        this.imapUrl = imapUrl;
    }

    @Override
    public void handle(String message) {
        System.out.printf("sending to %s: %s\n", imapUrl, message);
    }
}
