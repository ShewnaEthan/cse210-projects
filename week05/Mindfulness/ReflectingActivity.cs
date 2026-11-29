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
        return "";
    }
    public void DisplayPrompt()
    {
        
    }
    public void DisplayQuestions()
    {
        
    }
}