package hr.algebra.observer;

public class PushNotificationSubscriber implements Subscriber {

    private final String webhook;

    public PushNotificationSubscriber(String webhook) {
        this.webhook = webhook;
    }

    @Override
    public void handle(String message) {
        System.out.printf("sending to %s: %s\n", webhook, message);
    }
}
