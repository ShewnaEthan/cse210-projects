public class Activity
{
    private string _name;
    private string _description;
    private string _duration;
    public void Activity(string name, string description, string duration)
    {
        _name = name;
        _description = description;
        _duration = duration;
    }
    public void DisplayStartingMessage()
    {
        Console.WriteLine($"Welcome to the {_name} Activity!");
        Console.WriteLine();
        Console.WriteLine(_description);
    }
    public void DisplayEndingMessage()
    {
        Console.WriteLine("Well Done!");
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name} Activity");
    }
    public void DisplaySpinner(int seconds)
    {
        
    }
    public void ShowCountDown(int seconds)
    {
        
    }
}