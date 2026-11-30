public class ReflectingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;
    public ReflectingActivity(string name, string description, int duration, List<string> prompts, List<string> questions) : base(name, description, duration)
    {
        SetName(name);
        SetDescription(description);
        SetDuration(duration);
        _prompts = prompts;
        _questions = questions;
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
        Console.WriteLine();
        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();
        DisplayPrompt();
        Console.WriteLine();
        Console.Write("When you have something in mind press enter to continue.");
        Console.ReadLine();
        Console.WriteLine("Now consider each of the following questions as they relate to this experience.");
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.WriteLine();
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(GetDuration());
        Console.Clear();
        while (DateTime.Now <= endTime)
        {
            DisplayQuestion();
            DisplaySpinner(8);
        }
        UpdateTotalDuration();
        Console.WriteLine("");
        DisplayEndingMessage();
    }
    public string GetRandomPrompt()
    {
        Random randomgenerator = new Random();
        int magicNum = randomgenerator.Next(0, _prompts.Count);
        string prompt = _prompts[magicNum];
        return prompt;
    }
    public string GetRandomQuestion()
    {
        Random randomgenerator = new Random();
        int magicNum = randomgenerator.Next(0, _questions.Count);
        string question = _questions[magicNum];
        return question;
    }
    public void DisplayPrompt()
    {
        Console.WriteLine($" --- {GetRandomPrompt()} ---");
    }
    public void DisplayQuestion()
    {
        Console.WriteLine($"> {GetRandomQuestion()}");
    }
}