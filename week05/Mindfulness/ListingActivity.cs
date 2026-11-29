public class ListingActivity : Activity
{
    private int _count;
    private List<string> _prompts;
    public ListingActivity(string name, string description, int duration, List<string> prompts, int count) : base(name, description, duration)
    {
        SetName(name);
        SetDescription(description);
        SetDuration(duration);
        _prompts = prompts;
        _count = count;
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
    public List<string> GetListFromUser()
    {
        Console.Write(">");
        List<string> userList = [];
        userList.Add(Console.ReadLine());
        return userList;
    }
}