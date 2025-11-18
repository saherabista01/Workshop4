public enum DayType
{
    Weekday,
    Weekend
}
public record Book(string Title, string Author, double Price);



namespace Assignment
{
    public enum DayType
    {
        Weekday,
        Weekend
    }

    public record Book(string Title, string Author, double Price);

    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.Write("Enter a day (e.g., Sunday): ");
            string inputDay = Console.ReadLine().Trim().ToLower();

            DayType dayType;

            if (inputDay == "friday" || inputDay == "saturday")
            {
                dayType = DayType.Weekend;
            }
            else
            {
                dayType = DayType.Weekday;
            }

            Console.WriteLine("It is: " + dayType);
            Console.WriteLine();


            Book book1 = new Book("C# Basics", "John Doe", 499.99);

            
            Book book2 = book1 with { Title = "Advanced C#", Price = 799.99 };

      
            Console.WriteLine("Original Book Object:");
            Console.WriteLine($"Title: {book1.Title}");
            Console.WriteLine($"Author: {book1.Author}");
            Console.WriteLine($"Price: {book1.Price}");
        }
    }
}
