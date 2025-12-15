package hr.algebra;

import hr.algebra.observer.Subscriber;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class Publisher {

    private final List<Subscriber> subscribers;

    public Publisher() {
        this.subscribers = new ArrayList<>();
    }

    public void addSubscriber(Subscriber subscriber) {
        this.subscribers.add(subscriber);
    }

    public void removeSubscriber(Subscriber subscriber) {
        this.subscribers.remove(subscriber);
    }

    public void mainLogic() throws InterruptedException {
        // we continuously check for updates on the service
        // when there is an update, data is stored in the message
        // then we notify the concerned subscribers (handlers)
        while(true)
        {
            String message = LocalDateTime.now().toString();

            for (Subscriber sub : subscribers) {
                sub.handle(message);
            }

            Thread.sleep(500);
        }
    }
}
