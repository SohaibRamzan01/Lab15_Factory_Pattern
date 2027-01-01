using DesignPattern_Factory;

Console.WriteLine("1. Email");
Console.WriteLine("2. SMS");
Console.Write("Select Notification: ");

// Validate input before asking the factory to create a notification.
if (!int.TryParse(Console.ReadLine(), out int choice) || (choice != 1 && choice != 2))
{
    Console.WriteLine("Invalid choice.");
    return;
}

string type = choice == 1 ? "Email" : "SMS";
INotification notification = NotificationFactory.Create(type);
notification.Send("Welcome to our system!");
