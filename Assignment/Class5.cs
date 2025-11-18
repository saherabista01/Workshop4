using System;

class class5
{
    static void Main(string[] args)
    {
        int marks, total;

        Console.Write("Enter marks obtained: ");
        if (!int.TryParse(Console.ReadLine(), out marks))
        {
            Console.WriteLine("Invalid input for marks!");
            return;
        }

        Console.Write("Enter total marks: ");
        if (!int.TryParse(Console.ReadLine(), out total))
        {
            Console.WriteLine("Invalid input for total marks!");
            return;
        }

       
        double percentage = (double)marks / total * 100;

        Console.WriteLine("Percentage: " + percentage);
    }
}
