public class Player
{
   
    public string playerName;
    public int level;
    public int health;

  
    public Player()
    {
        Console.WriteLine("Default constructor has been called");
    }

   
    public Player(string playerName, int level, int health)
    {
        this.playerName = playerName;
        this.level = level;
        this.health = health;
    }
}

class class3
{
    static void Main(string[] args)
    {
        
        Player p1 = new Player("Rohan",7,95);

       
       
        Console.WriteLine("Name: " + p1.playerName);
        Console.WriteLine("Level: " + p1.level);
        Console.WriteLine("Health: " + p1.health);

       
        Player p2 = new Player("Alex", 5, 100);



        Console.WriteLine("Name: " + p2.playerName);
        Console.WriteLine("Level: " + p2.level);
        Console.WriteLine("Health: " + p2.health);
    }
}
