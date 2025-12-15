package hr.algebra;

import hr.algebra.observer.EmailSubscriber;
import hr.algebra.observer.PushNotificationSubscriber;

public class Main {
    public static void main(String[] args) {

        EmailSubscriber emailSubscriber = new EmailSubscriber("localhost");
        PushNotificationSubscriber pushNotificationSubscriber = new PushNotificationSubscriber("example.com/webhook");

        Publisher publisher = new Publisher();
        publisher.addSubscriber(emailSubscriber);
        publisher.addSubscriber(pushNotificationSubscriber);

        try {
            publisher.mainLogic();
        } catch (InterruptedException e) {
            System.err.println(e.getMessage());
        }
    }
}