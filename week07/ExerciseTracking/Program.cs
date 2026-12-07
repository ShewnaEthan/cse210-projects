using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = [];
        RunningActivity runningActivity = new RunningActivity("Running", "Dec 12th 2026", 30, 5.3);
        activities.Add(runningActivity);
        CyclingActivity cyclingActivity = new CyclingActivity("Cycling", "Dec 12th 2026", 60, 20);
        activities.Add(cyclingActivity);
        SwimmingActivity swimmingActivity = new SwimmingActivity("Swimming", "Dec 12th 2026", 10, 7);
        activities.Add(swimmingActivity);

        foreach(Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}