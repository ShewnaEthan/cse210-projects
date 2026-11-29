public class ReflectingActivity
{
    private List<string> _prompts;
    private List<string> _questions;
    public ReflectingActivity(string name, string description, string duration, string prompts, string questions) : base(name, description, duration)
    {
        _name = name;
        _description = description;
        _duration = duration;
        _prompts = prompts;
        _questions = questions;
    }
    public void Run()
    {
        
    }
    public string GetRandomPrompt()
    {
        return "";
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