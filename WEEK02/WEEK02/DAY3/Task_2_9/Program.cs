public class AlarmEventArgs : EventArgs
{
    public DateTime AlarmTime { get; }

    public AlarmEventArgs(DateTime alarmTime)
    {
        AlarmTime = alarmTime;
    }
}

public class AlarmClock
{
    public event EventHandler<AlarmEventArgs>? OnAlarmRing;

    public void RingAlarm()
    {
        OnAlarmRing?.Invoke(this, new AlarmEventArgs(DateTime.Now));
    }
}

public class Person
{
    public string Name { get; set; }

    public Person(string name)
    {
        Name = name;
    }

    public void HandleAlarm(object? sender, AlarmEventArgs e)
    {
        Console.WriteLine($"{Name} wakes up at {e.AlarmTime}");
    }
}

public class CoffeeMachine
{
    public void HandleAlarm(object? sender, AlarmEventArgs e)
    {
        Console.WriteLine($"CoffeeMachine starts brewing at {e.AlarmTime}");
    }
}

public class Program
{
    public static void Main()
    {
        var alarmClock = new AlarmClock();
        var person = new Person("Alex");
        var coffeeMachine = new CoffeeMachine();

        alarmClock.OnAlarmRing += person.HandleAlarm;
        alarmClock.OnAlarmRing += coffeeMachine.HandleAlarm;

        alarmClock.RingAlarm();
    }
}
