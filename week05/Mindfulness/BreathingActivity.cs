public class BreathingActivity : Activity
{
    public BreathingActivity(string name, string description, int duration) : base(name, description, duration)
    {
        SetName(name);
        SetDescription(description);
        SetDuration(duration);
    }
    public void Run()
    {
        DisplayStartingMessage();
        Console.WriteLine("");
        Console.Write("How long, in seconds, would you like to do the activity for? ");
        SetDuration(int.Parse(Console.ReadLine()));
         Console.Clear();
        Console.WriteLine("Get Ready...");
        DisplaySpinner(5);
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(GetDuration());
        while (DateTime.Now <= endTime)
        {
            Console.WriteLine("");
            Console.Write("Breath in...");
            ShowCountDown(4);
            Console.WriteLine("");
            Console.Write("Breath out...");
            ShowCountDown(6);
        }
        UpdateTotalDuration();
        Console.WriteLine("");
        DisplayEndingMessage();
        
    }
}