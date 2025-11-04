using System;

public class Program
{
    public static void Main()
    {
        // Part 1
        int a = 5;
        string b = "5";
        double c = 5.0;

        Console.WriteLine($"a + c = {a + c}");
        Console.WriteLine($"b + c = {b + c}");
        Console.WriteLine($"int.Parse(b) + a = {int.Parse(b) + a}");
        Console.WriteLine($"a.ToString() + b = {a.ToString() + b}");
        Console.WriteLine($"(float)a + c = {(float)a + c}");

        // Part 2
        object x = 10;
        Console.WriteLine($"x = {x}, type = {x.GetType()}");
        x = "ten";
        Console.WriteLine($"x = {x}, type = {x.GetType()}");
        x = true;
        Console.WriteLine($"x = {x}, type = {x.GetType()}");

        // Part 3
        var p1 = new Person("Guga", 27);
        Console.WriteLine(p1);
        var p2 = p1 with { Age = 28 };
        Console.WriteLine(p2);
    }
}

public record Person(string Name, int Age);
