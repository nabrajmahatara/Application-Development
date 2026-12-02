public class Program
{
    public static void Main(string[] args)
    {
        Task1();
        Task2();
        Task3();
        Task4();
        Task5();
        Task6();
    }

    static void Task1()
    {
        Console.WriteLine("Task 1");

        Student student1 = new Student();
        Student student2 = new Student();

        student1.Name = "Nabraj MAHATARA";
        student1.Age = 20;
        student1.Address = "Pokhara";

        student2.Name = "Samrat Sen";
        student2.Age = 26;
        student2.Address = "Rithepani";

        Console.WriteLine($"Student 1: {student1.Name}, {student1.Age}, {student1.Address}");
        Console.WriteLine($"Student 2: {student2.Name}, {student2.Age}, {student2.Address}");
        Console.WriteLine($"College: {Student.college}");
        Console.WriteLine();
    }

    static void Task2()
    {
        Console.WriteLine("Task 2");

        Calculator calculator = new Calculator();

        calculator.PrintWelcome();
        Console.WriteLine($"Add: {calculator.Add(10, 20)}");
        Console.WriteLine($"Multiply: {calculator.Multiply(4, 5)}");
        Console.WriteLine($"Multiply with default: {calculator.Multiply(7)}");
        Console.WriteLine();
    }

    static void Task3()
    {
        Console.WriteLine("Task 3");

        ParameterDemo demo = new ParameterDemo();

        int number = 10;
        demo.Increase(ref number);
        Console.WriteLine($"Increase: {number}");

        string fullName;
        demo.GetFullName(out fullName);
        Console.WriteLine($"Full name: {fullName}");

        Console.WriteLine($"SumAll: {demo.SumAll(1, 2, 3, 4, 5)}");
        Console.WriteLine();
    }

    static void Task4()
    {
        Console.WriteLine("Task 4");

        Player player1 = new Player();
        Player player2 = new Player("Hero123", 5, 100);

        Console.WriteLine($"Player 1: {player1.playerName}, {player1.level}, {player1.health}");
        Console.WriteLine($"Player 2: {player2.playerName}, {player2.level}, {player2.health}");
        Console.WriteLine();
    }

    static void Task5()
    {
        Console.WriteLine("Task 5");

        Console.Write("Enter the day: ");
        string? day = Console.ReadLine();

        if (day == "Friday" || day == "Saturday")
        {
            Console.WriteLine("It is: " + DayType.Weekend);
        }
        else
        {
            Console.WriteLine("It is: " + DayType.Weekday);
        }

        Book book1 = new Book("C# Basics", "John Smith", 500);
        Book book2 = book1 with { title = "Advanced C#", price = 750 };

        Console.WriteLine(book1);

        var (title, author, price) = book2;
        Console.WriteLine(title);
        Console.WriteLine(author);
        Console.WriteLine(price);
        Console.WriteLine();
    }

    static void Task6()
    {
        Console.WriteLine("Task 6");

        Console.Write("Enter marks: ");
        int.TryParse(Console.ReadLine(), out int marks);

        Console.Write("Enter total: ");
        int.TryParse(Console.ReadLine(), out int total);

        double percentage = marks / total * 100;
        Console.WriteLine($"Percentage: {percentage}");
        /*debugged*/
        double percentage1 = (double)marks / total * 100;
        Console.WriteLine($"Percentage: {percentage1}");
    }
}

public class Student
{
    public string? Name;
    public int Age;
    public string? Address;

    public static string college = "Informatics college";
}

public class Calculator
{
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the Calculator");
    }

    public int Add(int numOne, int numTwo)
    {
        return numOne + numTwo;
    }

    public int Multiply(int numOne, int numTwo = 1)
    {
        return numOne * numTwo;
    }
}

public class ParameterDemo
{
    public void Increase(ref int number)
    {
        number = number + 10;
    }

    public void GetFullName(out string fullName)
    {
        fullName = "Your Full Name";
    }

    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach (int number in numbers)
        {
            sum = sum + number;
        }
        return sum;
    }
}

public class Player
{
    public string? playerName;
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

public enum DayType
{
    Weekday,
    Weekend
}

public record Book(string title, string author, double price);