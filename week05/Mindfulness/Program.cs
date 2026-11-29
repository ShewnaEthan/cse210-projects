using System;
using System.Diagnostics;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Mindfulness Project.");
        Activity activity = new Activity("test", "test", 5);
        activity.DisplaySpinner(5);
    }
}