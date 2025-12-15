using _5_Observer;

INotificationHandler emailHandler = new EmailNotificationHandler("localhost");
INotificationHandler pushHandler = new PushNotificationHandler("http://something/hook");


Observer observer = new Observer();
observer.AddHandler(emailHandler);
observer.AddHandler(pushHandler);

observer.MainLogic();
