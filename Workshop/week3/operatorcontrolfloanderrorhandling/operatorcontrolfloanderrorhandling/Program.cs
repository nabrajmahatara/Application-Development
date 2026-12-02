/* Task 1*/
public class Operators
{
    public void Add(int a, int b)
    {
        Console.WriteLine("Sum = " + (a + b));
    }

    public void Subtract(int a, int b)
    {
        Console.WriteLine("Difference = " + (a - b));
    }

    public void Multiply(int a, int b)
    {
        Console.WriteLine("Product = " + (a * b));
    }

    public void Divide(int a, int b)
    {
        Console.WriteLine("Division = " + (a / b));
    }

    public void OddEvenFinder(int number)
    {
        string result = (number % 2 == 0) ? "Even Number" : "Odd Number";
        Console.WriteLine(result);
    }

}
public class Program
{
    static void Main(string[] args)
    {
        Operators op = new Operators();

        op.Add(10, 5);
        op.Subtract(10, 5);
        op.Multiply(10, 5);
        op.Divide(10, 5);
        op.OddEvenFinder(7);
        op.OddEvenFinder(8);
        NullOperations nullOps = new NullOperations();
        nullOps.PerformNullChecks();
    }
}

/* Task 2*/
public class NullOperations
{
    public void PerformNullChecks()
    {
        string username = null;

        string output1 = (username == null) ? "Username is not available" : username;
        Console.WriteLine(output1);

        string output2 = username ?? "Username is not available";
        Console.WriteLine(output2);

        username ??= "Nabraj";
        Console.WriteLine("Updated username: " + username);
    }
}

/* Task 3*/
public class AgeCheck
{
    public void CheckAge()
    {
        Console.Write("Enter age: ");
        int age = int.Parse(Console.ReadLine());

        if (age < 13)
        {
            Console.WriteLine("Child");
        }
        else if (age <= 19)
        {
            Console.WriteLine("Teenager");
        }
        else
        {
            Console.WriteLine("Adult");
        }
    }
}

/* Task 4*/

public class Switch
{
    public void ifelseSwitch()
    {
        Console.Write("Enter a day number (1-7): ");
        int day = int.Parse(Console.ReadLine());
        switch (day)
        {
            case 1:
                Console.WriteLine("Sunday"); break;
            case 2:
                Console.WriteLine("Monday"); break;
            case 3:
                Console.WriteLine("Tuesday"); break;
            case 4:
                Console.WriteLine("Wednesday"); break;
            case 5:
                Console.WriteLine("Thursday"); break;
            case 6:
                Console.WriteLine("Friday"); break;
            case 7:
                Console.WriteLine("Saturday"); break;
            default:
                Console.WriteLine("Invalid day number"); break;
        }
    }
}

/* Task 5*/

public class Loops
{
    public void SumToN()
    {
        Console.Write("Enter N: ");
        int n = int.Parse(Console.ReadLine());
        int sum = 0;

        for (int i = 1; i <= n; i++)
        {
            sum = sum + i;
        }

        Console.WriteLine("Sum = " + sum);
    }

    public void WhileLoop()
    {
        int i = 0;

        while (i < 20)
        {
            i++;

            if (i % 4 == 0)
            {
                continue;
            }

            if (i == 15)
            {
                break;
            }

            Console.WriteLine(i);
        }
    }

    public void ArraySum()
    {
        int[] numbers = { 10, 20, 30, 40, 50 };
        int sum = 0;

        foreach (int n in numbers)
        {
            sum = sum + n;
        }

        Console.WriteLine("Array sum = " + sum);
    }
}

/* Task 6*/
public class ErrorHandling
{
    public void ConvertNumber()
    {
        try
        {
            Console.Write("Enter a number: ");
            int number = int.Parse(Console.ReadLine());
            Console.WriteLine("You entered: " + number);
        }
        catch (Exception)
        {
            Console.WriteLine("Invalid number format");
        }
        finally
        {
            Console.WriteLine("Program Executed");
        }
    }

    public void CheckPassword()
    {
        try
        {
            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            if (password.Length < 6)
            {
                throw new Exception("Password must be at least 6 characters.");
            }

            Console.WriteLine("Password satisfied the requirement");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}



