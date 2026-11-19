using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = [];

        Video newVideo = new Video("Fishy Science", "Why 100% Pure Water is Dangerous [Shocking Warning]", 241);
        newVideo.AddComment("User403857", "I was taught that you'd die from drinking distilted water, good to know it's not that dangerous");
        newVideo.AddComment("mechez774", "Distilled water distributed in plastic jugs is no longer distilled - it now contains microplastics");
        newVideo.AddComment("User23084659", "First");
        videos.Add(newVideo);

        newVideo = new Video("Cheese_Rosicco", "Supraland Any% Glitchless in 32m 56s", 2423);
        newVideo.AddComment("Sophia932", "GG, congrats on the sub 33");
        newVideo.AddComment("DavidM", "Woah cool strats, thanks for playing my game :)");
        newVideo.AddComment("SillyGoose11", "The grind is over!");
        videos.Add(newVideo);

        newVideo = new Video("Salad Tosser", "Ranking my favorite salad recipes", 1553);
        newVideo.AddComment("Ranch_fiend", "All the ones without ranch are F tier and all the ones with ranch are S tier (as long as theres enough ranch)");
        newVideo.AddComment("GrandmaJekins361", "Could you give me your recipe for that Comlubian salad?");
        newVideo.AddComment("WeirdRyan9782", "I shouldn't have watch this video when hungry I want to try all of these at the same time.");
        videos.Add(newVideo);

        int count = 1;
        Console.Clear();
        foreach (Video video in videos)
        {
            Console.WriteLine();
            Console.WriteLine($"Video {count}:");
            video.DisplayVideo();
            count++;
        }
    }
}