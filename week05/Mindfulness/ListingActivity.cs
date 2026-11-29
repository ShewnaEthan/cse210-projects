public class ListingActivity : Activity
{
    private int _count;
    private List<string> _prompts;
    public ListingActivity(string name, string description, int duration, List<string> prompts) : base(name, description, duration)
    {
        SetName(name);
        SetDescription(description);
        SetDuration(duration);
        _prompts = prompts;
        _count = 0;
    }
    public void Run()
    {
        DisplayStartingMessage();
        Console.WriteLine("");
        Console.Write("How long, in seconds, would you like to do the activity for?");
        Console.Clear();
        SetDuration(int.Parse(Console.ReadLine()));
        Console.WriteLine("Get Ready...");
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