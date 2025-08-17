using System;


public class Program
{
    public static void Main()
    {
        Dictionary<string,int> Students = new Dictionary<string,int>()
        {
            {"Alice", 85},
            {"Bob", 92},
            {"Charlie", 78}
        };

        Console.WriteLine($"Student: Bob, Grade: {Students["Bob"]}");
        Console.ReadKey();

    }
}