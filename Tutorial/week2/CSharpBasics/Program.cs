public class Program
{
    public static void Main()
    {
        // C# FUNDAMENTALS
        // 1. C# Syntax Essentials
        SyntaxBasics();


        // 2. Variables & Memory
        VariablesAndMemory();

        //Strings
        StringsExamples();
    }
    /// <summary>
    ///  This method Helps to understand 
    /// Syntax Basics
    /// </summary>
    static void SyntaxBasics()
    {
        // 1. Comments
        //this is single line comment 

        /*
        This is multi line comment 
        You can use this comment on multiple lines
        */

        //2. Statements
        int age = 20;
        Console.WriteLine($"Age:{age}");

        //A block is a group of statements inside {}.
        if (age >= 20)
        {
            Console.WriteLine("You are adult");
            Console.WriteLine("This is a block of statements");
        }

        //Course , Semester , marks 
        String Course = "Computing";
        String Semester = "5th";
        int Marks = 85;
        Console.WriteLine($"Course: {Course}");
        Console.WriteLine($"Semester: {Semester}");
        Console.WriteLine($"Marks: {Marks}");

    }
    static void VariablesAndMemory()
    {
        // Console.WriteLine("Under VariablesAndMemory");

        //declare
        int age;
        //initialize
        age = 20;

        //combined 
        int score = 50;
        Console.WriteLine($"Score:{score}");

        // initialize a variable year to 2000, print the initial value 
        //and change the value to 2003 and print the updated value 

        //initialize 
        int year = 2000;
        Console.WriteLine($"initial year: {year}");
        year = 2003;
        Console.WriteLine($"updated year: {year}");


        // common datatypes in c#
        int studentCount = 30;
        long population = 30000000L;
        float temperature = 25.5f;
        double average = 85.75;
        decimal accountBalance = 15000.75m;
        char grade = 'A';
        bool isStudent = true;
        string name = "Anil";

        Console.WriteLine($"int: {studentCount}");
        Console.WriteLine($"long: {population}");
        Console.WriteLine($"float: {temperature}");
        Console.WriteLine($"double: {average}");
        Console.WriteLine($"decimal: {accountBalance}");
        Console.WriteLine($"char: {grade}");
        Console.WriteLine($"bool: {isStudent}");
        Console.WriteLine($"string: {name}");
    }
    static void StringsExamples()
    {
        //declare 
        String message = "Hello";
        String emptyText = "";

        Console.WriteLine($"The length of message is : {message.Length}");
        Console.WriteLine($"The length oF EmptyText message is : {emptyText.Length}");
        Console.WriteLine($" {message} to uppercase :{message.ToUpper()}");

        //escape characters
        //\n = new line
        // \t = adds a tab
        // \ = escapes

        Console.WriteLine("Hellos\nFrom C#");
        Console.WriteLine("Hellos\tFrom C#");

        //He said, "Hello World"
        Console.WriteLine("He said, \"Hello World\"");
        String path = "C:\\Users\\NABRAJ\\Documents\\Application development\\Tutorial\\week2\\CSharpBasics>";
        String path2 = @"C:\\Users\\NABRAJ\\Documents\\Application development\\Tutorial\\week2\\CSharpBasics>";

        // Item Price : 200 Quantity: 3 . Total:600
        int price = 200;
        int quantity = 3;
        int total = price * quantity;
        Console.WriteLine($"{"Item Price: " + price,-20}{"Quantity: " + quantity,-15}Total: {total}");
        // Console.WriteLine($"{"Item Price: " + price,-20}{"Quantity: " + quantity,-15}Total: {price * quantity}");

    }

}