public class ParameterDemo
{
    
    public void Increase(ref int number)
    {
        number += 10;
    }

    
    public void GetFullName(out string fullname)
    {
        fullname = "Sahera";   
    }

    
    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }
        return sum;
    }
}


class Class2
{
    static void Main(string[] args)
    {
       
        ParameterDemo demo = new ParameterDemo();

       
        int value = 20;
        demo.Increase(ref value);
        Console.WriteLine("Value after Increase: " + value);

        
        string fullName;
        demo.GetFullName(out fullName);
        Console.WriteLine("Full Name: " + fullName);

        int total = demo.SumAll(5, 10, 15, 20);
        Console.WriteLine("Sum of all numbers: " + total);
    }
}
