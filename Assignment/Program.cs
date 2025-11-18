public class Student
{
    // Instance fields
    public string name;
    public int age;
    public string course;

    // Static field
    public static string collegeName = "IIC";
}


class Program
{
    static void Main(string[] args)
    {
       
        Student s1 = new Student();
        s1.name = "Ram";
        s1.age = 21;
        s1.course = "Computing";

       
        Student s2 = new Student();
        s2.name = "Rita";
        s2.age = 22;
        s2.course = "Software Engineering";

       
        Console.WriteLine("---- Student 1 ----");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Course: " + s1.course);

        Console.WriteLine("\n---- Student 2 ----");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Course: " + s2.course);

     
        Console.WriteLine("\nCollege Name (Static Field): " + Student.collegeName);
    }
}
