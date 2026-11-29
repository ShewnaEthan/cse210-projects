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
        Console.WriteLine($" --- {GetRandomPrompt} ---");
    }
    public void DisplayQuestions()
    {
        Console.Write($"> {GetRandomQuestion}");
    }
}