public class Activity
{
    private string _name;
    private string _description;
    private int _duration;
    private int _totalDuration;
    public Activity(string name, string description, int duration)
    {
        _name = name;
        _description = description;
        _duration = duration;
        _totalDuration = 0;
    }
    public void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name} Activity!");
        Console.WriteLine();
        Console.WriteLine(_description);
    }
    public void DisplayEndingMessage()
    {
        Console.WriteLine("Well Done!");
        DisplaySpinner(3);
        Console.WriteLine();
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name} Activity");
        Console.WriteLine($"You have completed {_totalDuration} seconds in total.");
        DisplaySpinner(5);
    }
    public void DisplaySpinner(int seconds)
    {
        List<string> spinnerIcons = ["|","\\","-","/"];

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(seconds);

        int i = 0;

        while (DateTime.Now < endTime) 
        {
            string s = spinnerIcons[i];
            Console.Write(s);
            Thread.Sleep(750);
            Console.Write("\b \b");
            i++;

            if (i >= spinnerIcons.Count)
            {
                i = 0;
            }
        }

    }
    public void ShowCountDown(int seconds)
    {
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(seconds);

        while (DateTime.Now < endTime) 
        {
            Console.Write(seconds);
            Thread.Sleep(1000);
            Console.Write("\b \b");
            seconds--;
        }
    }
    public void UpdateTotalDuration()
    {
        _totalDuration += _duration;
    }
    public void SetName(string name)
    {
        _name = name;
    }
    public void SetDescription(string description)
    {
        _description = description;
    }
    public void SetDuration(int duration)
    {
        _duration = duration;
    }
    public string GetName()
    {
        return _name;
    }
    public string GetDescription()
    {
        return _description;
    }
    public int GetDuration()
    {
        return _duration;
    }
    public int GetTotalDuration()
    {
        return _totalDuration;
    }
}