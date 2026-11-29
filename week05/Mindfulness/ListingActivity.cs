public class ListingActivtiy
{
    private int _count;
    private List<string> _prompts;
    public ListingActivity(string name, string description, string duration, string prompts, string count) : base(name, description, duration)
    {
        _name = name;
        _description = description;
        _duration = duration;
        _prompts = prompts;
        _count = count;
    }
    public void Run()
    {
        
    }
    public void GetRandomPrompt()
    {
        
    }
    public List<string> GetListFromUser()
    {
        return ["test", "123"];
    }
}