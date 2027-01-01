namespace DesignPattern_Factory;

public static class NotificationFactory
{
    public static INotification Create(string type)
    {
        return type switch
        {
            "Email" => new EmailNotification(),
            "SMS" => new SmsNotification(),
            _ => throw new ArgumentException("Unknown notification type.", nameof(type))
        };
    }
}
