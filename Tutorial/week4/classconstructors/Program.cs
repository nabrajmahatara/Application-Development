// =====================================================================
// WEEK 4 TUTORIAL : Class, Object, Method, Constructor, Enum, Record, Debugging
// =====================================================================

public class Week4Tutorial
{
    public static void Main(string[] args)
    {
        ClassAndObject();
        BillingAndReturnTypes();
        DeliveryParameterTypes();
        SpaceConstructors();
        WeatherEnumExample();
        BookRecordExample();
        // MethodsAndReturnTypes();
        // ParameterTypes();
        // Constructors();
        // EnumExample();
        // RecordExample();
        // DebuggingExample();
    }

    // =================================================================
    // 1. CLASS, OBJECT & FIELDS
    // =================================================================
    //
    // CLASS
    // - A class is a blueprint (template).
    // - It keeps data (fields) and actions (methods) together.
    // - Example: "Mobile" is a class. It describes what every mobile has.
    //
    // OBJECT
    // - An object is a real thing made from the class.
    // - One class can make many objects.
    // - We use the "new" keyword:
    // Mobile mobile1 = new Mobile();
    //
    // FIELDS
    // - A field is a variable written inside a class.
    //
    // Instance field -> every object has its OWN copy.
    // Use object name: mobile1.brand
    //
    // Static field -> only ONE copy, SHARED by all objects.
    // Use class name: Mobile.shopName
    //
    // QUESTION
    // Create a class Mobile with 3 instance fields (brand, model, price)
    // and 1 static field (shopName). Create two objects, give them
    // different values and print everything.
    // =================================================================

    static void ClassAndObject()
    {
        Console.WriteLine("===== 1. Class, Object & Fields =====");

        // Mobile mobile1 = new Mobile();
        // mobile1.brand = "Samsung";
        // mobile1.model = "Galaxy A15";
        // mobile1.price = 25000;

        // Mobile mobile2 = new Mobile();
        // mobile2.brand = "Apple";
        // mobile2.model = "iPhone 13";
        // mobile2.price = 95000;

        // Mobile mobile3 = new Mobile();
        // mobile3.brand = "Apple";
        // mobile3.model = "iPhone 13";
        // mobile3.price = 95000;

        /*Game object example*/
        Game game = new Game();
        game.name = "Roblox";
        game.price = 2000;

        Game game2 = new Game();
        game2.name = "Minecraft";
        game2.price = 3500;

        Game game3 = new Game();
        game3.name = "World of Warcraft";
        game3.price = 4000;

        Console.WriteLine("compare game: " + (game2 == game3));
        Console.WriteLine($"Shop: {Game.shopName}");
        Console.WriteLine($"Game 1: {game.name}, Rs. {game.price}");
        Console.WriteLine($"Game 2: {game2.name}, Rs. {game2.price}");
        Console.WriteLine();

        // Console.WriteLine("Compare mobile: " + (mobile2 == mobile3));

        // Console.WriteLine($"Shop: {Mobile.shopName}");
        // Console.WriteLine($"Mobile 1: {mobile1.brand}, {mobile1.model}, Rs. {mobile1.price}");
        // Console.WriteLine($"Mobile 2: {mobile2.brand}, {mobile2.model}, Rs. {mobile2.price}");
        // Console.WriteLine();
    }

    // =================================================================
    // 2. METHODS & RETURN TYPES
    // =================================================================
    //
    // METHOD
    // - A method is a block of code that does one job.
    // - We write it once and can call (use) it many times.
    //
    // Syntax:
    // public returnType MethodName(parameters)
    // {
    // code
    // }
    //
    // RETURN TYPE
    // - void -> method gives nothing back. It just does something (like print).
    // - int / double / string -> method MUST give back a value using "return".
    //
    // OPTIONAL PARAMETER
    // - A parameter with a default value: int width = 5
    // - If we do not pass it, the default value is used.
    // - Optional parameters must come at the END.
    //
    // NAMED PARAMETER
    // - Pass values using the parameter name: Area(width: 2, length: 8)
    // - Order does not matter.
    //
    // QUESTION
    // Create a class Shapes with:
    // - void PrintTitle() -> prints "Welcome to Shape Calculator"
    // - int Subtract(int num1, int num2) -> returns num1 - num2
    // - int Area(int length, int width = 5) -> returns length * width
    // Create an object and call all methods.
    // =================================================================

    // static void MethodsAndReturnTypes()
    // {
    //     Console.WriteLine("===== 2. Methods & Return Types =====");

    //     Shapes shapes = new Shapes();

    //     shapes.PrintTitle();
    //     int difference = shapes.Subtract(10, 4);
    //     Console.WriteLine($"Subtract: {difference}");

    //     Console.WriteLine($"Area(4): {shapes.Area(4)}");
    //     Console.WriteLine($"Area(4, 3): {shapes.Area(4, 3)}");
    //     Console.WriteLine($"Area(width: 2, length: 8): {shapes.Area(width: 2, length: 8)}");
    //     Console.WriteLine();
    // }


    static void BillingAndReturnTypes()
    {
        Console.WriteLine("===== 2. Methods & Return Types =====");

        BillingCalculator billing = new BillingCalculator();

        billing.PrintHeader();
        int afterDiscount = billing.CalculateDiscount(5000, 500);
        Console.WriteLine($"After Discount: {afterDiscount}");

        Console.WriteLine($"FinalBill(1000): {billing.FinalBill(1000)}");
        Console.WriteLine($"FinalBill(1000, 5): {billing.FinalBill(1000, 5)}");
        Console.WriteLine($"FinalBill(taxPercent: 10, price: 2000): {billing.FinalBill(taxPercent: 10, price: 2000)}");
        Console.WriteLine();
    }


    // =================================================================
    // 3. PARAMETER TYPES (value, ref, out, params)
    // =================================================================
    //
    // VALUE (normal, no keyword)
    // - A COPY is sent to the method.
    // - Original variable does NOT change.
    //
    // ref
    // - The ORIGINAL variable is sent.
    // - Original variable DOES change.
    // - Variable must have a value before sending.
    // - Write "ref" in the method AND when calling.
    //
    // out
    // - Used to get a value OUT of a method.
    // - Variable does not need a value before sending.
    // - Method MUST give it a value.
    //
    // params
    // - Lets us send ANY number of values.
    // - Must be the LAST parameter.
    //
    // QUESTION
    // Create a class ParameterPractice with:
    // - AddFiveByValue(int number)
    // - AddFiveByRef(ref int number)
    // - GetCollegeName(out string collegeName)
    // - Total(params int[] numbers) -> returns the sum
    // Call them and see which one changes the original value.
    // =================================================================

    // static void ParameterTypes()
    // {
    //     Console.WriteLine("===== 3. Parameter Types =====");

    //     ParameterPractice practice = new ParameterPractice();

    //     int score = 10;
    //     Console.WriteLine($"Start: {score}");

    //     practice.AddFiveByValue(score);
    //     Console.WriteLine($"After value: {score}");

    //     practice.AddFiveByRef(ref score);
    //     Console.WriteLine($"After ref: {score}");

    //     practice.GetCollegeName(out string college, out string university);
    //     Console.WriteLine($"College: {college}");
    //     Console.WriteLine($"University: {university}");

    //     Console.WriteLine($"Total of 10, 20: {practice.Total(10, 20)}");
    //     Console.WriteLine($"Total of 5, 10, 15, 20: {practice.Total(5, 10, 15, 20)}");
    //     Console.WriteLine();
    // }

    static void DeliveryParameterTypes()
    {
        Console.WriteLine("===== 3. Parameter Types (Food Delivery) =====");

        DeliveryOrder order = new DeliveryOrder();

        int deliveryTime = 30;
        Console.WriteLine($"Estimated Time: {deliveryTime} mins"); // 30 mins

        order.AddDelayByValue(deliveryTime);
        Console.WriteLine($"After value: {deliveryTime} mins");   // Still 30 mins

        order.AddDelayByRef(ref deliveryTime);
        Console.WriteLine($"After ref: {deliveryTime} mins");     // Now 45 mins

        order.GetRiderDetails(out string rider, out string bikeNo);
        Console.WriteLine($"Rider: {rider}");
        Console.WriteLine($"Vehicle: {bikeNo}");

        Console.WriteLine($"Combo of 2 items: Rs. {order.CalculateOrderTotal(250, 120)}");
        Console.WriteLine($"Party of 4 items: Rs. {order.CalculateOrderTotal(300, 180, 90, 450)}");
        Console.WriteLine();
    }


    // =================================================================
    // 4. CONSTRUCTORS
    // =================================================================
    //
    // CONSTRUCTOR
    // - A special method that runs AUTOMATICALLY when we use "new".
    // - Used to give starting values to an object.
    //
    // RULES
    // - Same name as the class.
    // - No return type (not even void).
    //
    // TYPES
    // Default constructor -> no parameters: Laptop()
    // Parameterized constructor -> takes values: Laptop(string brand, int ram)
    //
    // NOTE
    // - "this.brand" = field of the class, "brand" = parameter.
    // - If no value is given, int = 0 and string = empty (null).
    //
    // QUESTION
    // Create a class Laptop with fields brand and ram.
    // - Default constructor prints "Default constructor called".
    // - Parameterized constructor sets brand and ram.
    // Create one object with each constructor and print their values.
    // =================================================================

    // static void Constructors()
    // {
    //     Console.WriteLine("===== 4. Constructors =====");

    //     Laptop laptop1 = new Laptop();
    //     Laptop laptop2 = new Laptop("Dell", 16);
    //     Laptop laptop3 = new Laptop("Apple", 16, 512);

    //     Console.WriteLine($"Laptop 1: {laptop1.brand}, {laptop1.ram} GB");
    //     Console.WriteLine($"Laptop 2: {laptop2.brand}, {laptop2.ram} GB");
    //     Console.WriteLine();
    // }

    static void SpaceConstructors()
    {
        Console.WriteLine("===== 4. Constructors (Space Mission) =====");

        Spacecraft ship1 = new Spacecraft();
        Spacecraft ship2 = new Spacecraft("Apollo 11", 3);
        Spacecraft ship3 = new Spacecraft("Artemis IV", 4, 2400.5);

        Console.WriteLine($"Ship 1: {ship1.missionName}, Crew: {ship1.crewCount}");
        Console.WriteLine($"Ship 2: {ship2.missionName}, Crew: {ship2.crewCount}");
        Console.WriteLine($"Ship 3: {ship3.missionName}, Crew: {ship3.crewCount}, Fuel: {ship3.fuelTons} tons");
        Console.WriteLine();
    }

    // =================================================================
    // 5. ENUM
    // =================================================================
    //
    // ENUM
    // - A list of fixed named values.
    // enum Result { Pass, Fail }
    // - Behind the scenes: Pass = 0, Fail = 1.
    // - Makes code easy to read: Result.Pass is clearer than 0.
    // - Used for fixed choices: days, status, colours, user roles.
    //
    // QUESTION
    // Create an enum Result with Pass and Fail.
    // Ask the user for marks. If marks >= 40 print Pass, else Fail.
    // =================================================================

    // static void EnumExample()
    // {
    //     Console.WriteLine("===== 5. Enum =====");

    //     Console.Write("Enter your marks: ");
    //     int marks = Convert.ToInt32(Console.ReadLine());

    //     Result result;

    //     if (marks >= 40)
    //     {
    //         result = Result.Pass;
    //     }
    //     else
    //     {
    //         result = Result.Fail;
    //     }

    //     Console.WriteLine($"Result: {result}");
    //     Console.WriteLine();
    // }


    static void WeatherEnumExample()
    {
        Console.WriteLine("===== 5. Enum (Weather Alert) =====");

        Console.Write("Enter current temperature (°C): ");
        int temp = Convert.ToInt32(Console.ReadLine());

        WeatherAlert alert;

        if (temp <= 5)
        {
            alert = WeatherAlert.Freezing;
        }
        else if (temp <= 30)
        {
            alert = WeatherAlert.Pleasant;
        }
        else
        {
            alert = WeatherAlert.Heatwave;
        }

        Console.WriteLine($"Alert Status: {alert}");
        Console.WriteLine();
    }


    // =================================================================
    // 6. RECORD
    // =================================================================
    //
    // WHAT IS A RECORD?
    // - A record is a special type used to store related data together.
    // - It is similar to a class, but records are mainly made for
    // STORING DATA and COMPARING objects by their VALUES.
    // - Examples: Student, Product, Employee, Customer information.
    //
    // SIMPLE RECORD (one line)
    // public record Student(string Name, int Age);
    // - "record Student" creates a record named Student.
    // - Name and Age become properties.
    // - new Student("Ram", 20) creates a new Student object.
    // - We read values using s1.Name and s1.Age.
    // - This one-line record is immutable (values cannot be changed).
    // - Printing a record shows all its values automatically.
    //
    // RECORD USING OBJECT INITIALIZER
    // - We can also write properties inside { } like a class:
    // public record StudentInfo
    // {
    // public string Name { get; set; }
    // public int Age { get; set; }
    // }
    // StudentInfo s1 = new StudentInfo { Name = "Ram", Age = 20 };
    //
    // CLASS vs RECORD (most important difference: comparing objects)
    // - Class : s1 == s2 -> False, even if values are the same.
    // Both are separate objects at different places (references)
    // in memory.
    // - Record : s1 == s2 -> True, because records compare VALUES.
    //
    // "with"
    // - We cannot change a record directly.
    // - "with" makes a COPY with some values changed:
    // Movie movie2 = movie1 with { Title = "New" };
    //
    // DECONSTRUCT
    // - Break a record into separate variables:
    // var (title, year) = movie2;
    //
    // QUESTION
    // Create a record Movie(string Title, int Year).
    // Make movie1, then make movie2 using "with" and change the Title.
    // Print movie1, then deconstruct movie2 and print its values.
    // =================================================================

    // static void RecordExample()
    // {
    //     Console.WriteLine("===== 6. Record =====");

    //     // Simple record
    //     Student s1 = new Student("Ram", 20);
    //     Console.WriteLine(s1.Name); // Ram
    //     Console.WriteLine(s1.Age); // 20

    //     // Record using object initializer
    //     StudentInfo info = new StudentInfo
    //     {
    //         Name = "Ram",
    //         Age = 20
    //     };
    //     Console.WriteLine(info.Name); // Ram
    //     Console.WriteLine(info.Age); // 20

    //     // Class vs Record comparison
    //     StudentClass c1 = new StudentClass { Name = "Ram", Age = 20 };
    //     StudentClass c2 = new StudentClass { Name = "Ram", Age = 20 };
    //     Console.WriteLine($"Class c1 == c2: {c1 == c2}"); // False

    //     Student r1 = new Student("Ram", 20);
    //     Student r2 = new Student("Ram", 20);
    //     Console.WriteLine($"Record r1 == r2: {r1 == r2}"); // True

    //     // "with" and deconstruct
    //     Movie movie1 = new Movie("Kabaddi", 2014);
    //     Movie movie2 = movie1 with { Title = "Kabaddi Kabaddi", Year = 2015 };

    //     Console.WriteLine(movie1);

    //     var (title, year) = movie2; //deconstruct
    //     Console.WriteLine($"Title: {title}");
    //     Console.WriteLine($"Year: {year}");
    //     Console.WriteLine();
    // }

    static void BookRecordExample()
    {
        Console.WriteLine("===== 6. Record (Books & Trekking) =====");

        // Simple positional record
        Book b1 = new Book("Palpasa Cafe", 248);
        Console.WriteLine(b1.Title); // Palpasa Cafe
        Console.WriteLine(b1.Pages); // 248

        // Record using object initializer
        BookDetails details = new BookDetails
        {
            Title = "Palpasa Cafe",
            Pages = 248
        };
        Console.WriteLine(details.Title); // Palpasa Cafe
        Console.WriteLine(details.Pages); // 248

        // Class vs Record comparison
        BookClass c1 = new BookClass { Title = "Palpasa Cafe", Pages = 248 };
        BookClass c2 = new BookClass { Title = "Palpasa Cafe", Pages = 248 };
        Console.WriteLine($"Class c1 == c2: {c1 == c2}"); // False (compares memory address)

        Book r1 = new Book("Palpasa Cafe", 248);
        Book r2 = new Book("Palpasa Cafe", 248);
        Console.WriteLine($"Record r1 == r2: {r1 == r2}"); // True (compares actual data/values)

        // "with" expression and deconstruct
        TrekRoute trek1 = new TrekRoute("Annapurna Base Camp", 7);
        TrekRoute trek2 = trek1 with { RouteName = "Annapurna Circuit", Days = 14 };

        Console.WriteLine(trek1); // Prints formatted: TrekRoute { RouteName = Annapurna Base Camp, Days = 7 }

        var (routeName, days) = trek2; // Deconstruct
        Console.WriteLine($"Route: {routeName}");
        Console.WriteLine($"Days: {days}");
        Console.WriteLine();
    }


    // =================================================================
    // 7. DEBUGGING
    // =================================================================
    //
    // DEBUGGING
    // - Finding and fixing mistakes (bugs) in our code.
    //
    // HOW TO DEBUG IN VS / VS CODE
    // - Breakpoint : click on the left side of a line (red dot).
    // The program will stop there.
    // - F5 : start debugging.
    // - F10 : go to the next line.
    // - Hover on a variable or check the Locals / Watch window
    // to see its value.
    //
    // int.TryParse
    // - Converts text to a number without crashing.
    // - Returns true if it worked, false if not.
    //
    // QUESTION
    // Ask the user for 3 subject marks.
    // Calculate: double average = (sub1 + sub2 + sub3) / 3;
    // Put a breakpoint on the average line and check the value.
    // Try 70, 80, 85. Answer should be 78.33 but we get 78. Why?
    //
    // ANSWER
    // - All values are int, so int / int removes the decimal part.
    // - 235 / 3 = 78 (not 78.33)
    // - FIX: divide by 3.0 instead of 3.
    // =================================================================

    static void DebuggingExample()
    {
        Console.WriteLine("===== 7. Debugging =====");

        Console.Write("Enter marks 1: ");
        int.TryParse(Console.ReadLine(), out int sub1);

        Console.Write("Enter marks 2: ");
        int.TryParse(Console.ReadLine(), out int sub2);

        Console.Write("Enter marks 3: ");
        int.TryParse(Console.ReadLine(), out int sub3);

        double wrongAverage = (sub1 + sub2 + sub3) / 3;
        Console.WriteLine($"Wrong average: {wrongAverage}");

        double correctAverage = (sub1 + sub2 + sub3) / 3.0;
        Console.WriteLine($"Correct average: {correctAverage:F2}");
        Console.WriteLine();
    }
}

// =====================================================================
// CLASSES, ENUM AND RECORD USED ABOVE
// =====================================================================

public class Game
{
    public string name = "";
    public double price;

    public static string shopName = "Nepal Store";
}
// public class Mobile
// {
//     public string brand = "";
//     public string model = "";
//     public double price;

//     public static string shopName = "Hamro Mobile Store";
// }

// public class Shapes
// {
//     public void PrintTitle()
//     {
//         Console.WriteLine("Welcome to Shape Calculator");
//     }

//     public int Subtract(int num1, int num2)
//     {
//         return num1 - num2;
//     }

//     public int Area(int length, int width = 5)
//     {
//         return length * width;
//     }
// }

public class BillingCalculator
{
    public void PrintHeader()
    {
        Console.WriteLine("===== Welcome to Billing Calculator =====");
    }

    public int CalculateDiscount(int totalAmount, int discountAmount)
    {
        return totalAmount - discountAmount;
    }

    public double FinalBill(double price, double taxPercent = 13)
    {
        return price + (price * taxPercent / 100);
    }
}

public class DeliveryOrder
{
    // 1. Value parameter: modifies a copy; original deliveryTime stays unchanged
    public void AddDelayByValue(int minutes)
    {
        minutes += 15;
    }

    // 2. ref parameter: modifies the original deliveryTime variable directly
    public void AddDelayByRef(ref int minutes)
    {
        minutes += 15;
    }

    // 3. out parameters: returns two separate pieces of info from the method
    public void GetRiderDetails(out string riderName, out string vehicleNumber)
    {
        riderName = "Suman Gurung";
        vehicleNumber = "Ga 12 Pa 4589";
    }

    // 4. params: calculates total price from any number of food items
    public int CalculateOrderTotal(params int[] itemPrices)
    {
        int total = 0;
        foreach (int price in itemPrices)
        {
            total += price;
        }
        return total;
    }
}


// public class ParameterPractice
// {
//     public void AddFiveByValue(int number)
//     {
//         number = number + 5;
//     }

//     public void AddFiveByRef(ref int number)
//     {
//         number = number + 5;
//     }

//     public void GetCollegeName(out string collegeName, out string university)
//     {
//         collegeName = "Islington College";
//         university = "London Metropolitan";
//     }

//     public int Total(params int[] numbers)
//     {
//         int sum = 0;

//         foreach (int number in numbers)
//         {
//             sum = sum + number;
//         }

//         return sum;
//     }
// }

// public class Laptop
// {
//     public string? brand;
//     public int ram;
//     public int storage;

//     public Laptop()
//     {
//         Console.WriteLine("Default constructor called");
//     }

//     public Laptop(string brand, int ram)
//     {
//         this.brand = brand;
//         this.ram = ram;
//     }
//     public Laptop(string brand, int ram, int storage)
//     {
//         this.brand = brand;
//         this.ram = ram;
//         this.storage = storage;
//     }
// }

public class Spacecraft
{
    public string missionName;
    public int crewCount;
    public double fuelTons;

    // 1. Default constructor (no arguments)
    public Spacecraft()
    {
        Console.WriteLine("Unassigned spacecraft initialized");
    }

    // 2. Parameterized constructor (2 arguments)
    public Spacecraft(string missionName, int crewCount)
    {
        this.missionName = missionName;
        this.crewCount = crewCount;
    }

    // 3. Overloaded constructor (3 arguments)
    public Spacecraft(string missionName, int crewCount, double fuelTons)
    {
        this.missionName = missionName;
        this.crewCount = crewCount;
        this.fuelTons = fuelTons;
    }
}



// public enum Result
// {
//     Pass,
//     Fail
// }


public enum WeatherAlert
{
    Freezing,
    Pleasant,
    Heatwave
}

// public record Movie(string Title, int Year);

// public record Student(string Name, int Age);

// public record StudentInfo
// {
//     public string Name { get; set; } = "";
//     public int Age { get; set; }
// }

// public class StudentClass
// {
//     public string Name { get; set; } = "";
//     public int Age { get; set; }
// }

public record Book(string Title, int Pages);

public record BookDetails
{
    public string Title { get; init; }
    public int Pages { get; init; }
}

public class BookClass
{
    public string Title { get; set; }
    public int Pages { get; set; }
}

// 4. Positional record for 'with' and deconstruction
public record TrekRoute(string RouteName, int Days);

