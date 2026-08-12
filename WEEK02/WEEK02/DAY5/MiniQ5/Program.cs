public delegate void NotificationSender(string message);

public class EmailSender
{
    public void Send(string message)
    {
        Console.WriteLine($"Email sent: {message}");
    }
}

public class SmsSender
{
    public void Send(string message)
    {
        Console.WriteLine($"Sms sent: {message}");
    }
}

public class PushSender
{
    public void Send(string message)
    {
        Console.WriteLine($"Push sent: {message}");
    }
}

public class NotificationSentEventArgs : EventArgs
{
    public string Message { get; }
    public string Channel { get; }

    public NotificationSentEventArgs(string channel, string message)
    {
        Channel = channel;
        Message = message;
    }
}

public class NotificationService
{
    private readonly NotificationSender sender;
    private readonly string channelName;

    public event EventHandler<NotificationSentEventArgs>? OnNotificationSent;

    public NotificationService(NotificationSender sender, string channelName)
    {
        this.sender = sender;
        this.channelName = channelName;
    }

    public void Notify(string message)
    {
        sender(message);
        OnNotificationSent?.Invoke(this, new NotificationSentEventArgs(channelName, message));
    }
}

public class Program
{
    public static void LogToConsole(object? sender, NotificationSentEventArgs e)
    {
        Console.WriteLine($"Logged: [{e.Channel}] {e.Message}");
    }

    public static void Main()
    {
        var emailSender = new EmailSender();
        var smsSender = new SmsSender();
        var pushSender = new PushSender();

        var emailService = new NotificationService(emailSender.Send, "Email");
        var smsService = new NotificationService(smsSender.Send, "Sms");
        var pushService = new NotificationService(pushSender.Send, "Push");

        emailService.OnNotificationSent += LogToConsole;
        smsService.OnNotificationSent += LogToConsole;
        pushService.OnNotificationSent += LogToConsole;

        emailService.Notify("Your order has shipped");
        smsService.Notify("Your OTP is 4821");
        pushService.Notify("You have a new message");
    }
}
