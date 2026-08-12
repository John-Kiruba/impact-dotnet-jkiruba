public abstract class Notification
{
    public virtual void Send()
    {
        Console.WriteLine("Sending generic notification");
    }
}

public class EmailNotification : Notification
{
    public sealed override void Send()
    {
        Console.WriteLine("Sending email notification");
    }
}

public class SmsNotification : Notification
{
    public override void Send()
    {
        Console.WriteLine("Sending sms notification");
    }
}

public class PushNotification : Notification
{
    public override void Send()
    {
        Console.WriteLine("Sending push notification");
    }
}

public class Program
{
    public static void Main()
    {
        Notification email = new EmailNotification();
        Notification sms = new SmsNotification();
        Notification push = new PushNotification();

        email.Send();
        sms.Send();
        push.Send();

        Console.WriteLine();
        Console.WriteLine("Attempting to override EmailNotification.Send() again in a derived class produces:");
        Console.WriteLine("CS0239: 'FurtherEmailNotification.Send()': cannot override inherited member 'EmailNotification.Send()' because it is sealed");
    }
}
