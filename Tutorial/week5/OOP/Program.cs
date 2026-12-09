// =====================================================================
// WEEK 5 TUTORIAL : OOP Principles
// 1. Encapsulation
// 2. Inheritance
// 3. Polymorphism (Overloading + Overriding)
// 4. Keywords (virtual, override, base, sealed, new, protected)
// 5. Abstraction (abstract class, abstract method)
// 6. All together (Library)
// =====================================================================
//
// THE 4 PILLARS OF OOP
//
// Encapsulation -> HIDE the data, give safe access through properties/methods.
// Inheritance -> REUSE code. A child class gets everything from a parent class.
// Polymorphism -> ONE name, MANY forms. Same method call, different behaviour.
// Abstraction -> Show WHAT an object does, hide HOW it does it.
//
// Each topic below is in its own namespace, so class names can be
// used again in different topics.
// =====================================================================
//
// WHAT IS A CONSTRUCTOR?
// - A special method that runs AUTOMATICALLY when you write "new ClassName(...)".
// - Its job: set up the new object (give starting values to its fields).
// - Rules:
//     * Same name as the class.
//     * NO return type (not even void).
//     * Can take parameters, e.g. public Student(string rollNo, int marks)
//     * Can be overloaded (many constructors with different parameters).
// - If you write no constructor, C# gives a hidden empty one: public Student() { }
// - "this.x = x" -> left "this.x" is the FIELD, right "x" is the PARAMETER.
// - ": base(...)" -> call the PARENT's constructor first (Inheritance).
//
//   Student s = new Student("S-101", 60);
//          |        |          |
//        variable  new = create object, then run the constructor with these values
// =====================================================================

namespace Week5
{
    public class Week5Tutorial
    {
        public static void Main(string[] args)                // Program starts here
        {
            // Run one topic at a time.                        // Uncomment a line to run that topic
            // EncapsulationTopic.Demo.Run();
            // InheritanceTopic.Demo.Run();
            // PolymorphismTopic.Demo.RunOverloading();
            PolymorphismTopic.Demo.RunOverriding();           // Runs topic 3B
            KeywordsTopic.Demo.Run();                         // Runs topic 4
            // AbstractionTopic.Demo.Run();

            // NEW PRACTICE PROGRAMS - uncomment one at a time
            // ConstructorTopic.Demo.Run();                  // Book
            // EncapsulationTopic.Demo.Run2();               // BankAccount
            // InheritanceTopic.Demo.Run2();                 // Vehicle, Car, Bike, ElectricCar
            // PolymorphismTopic.Demo.RunOverloading2();     // AreaCalculator
            // PolymorphismTopic.Demo.RunOverriding2();      // Instrument
            // KeywordsTopic.Demo.Run2();                    // Device, Phone, Teacher
            // AbstractionTopic.Demo.Run2();                 // Delivery, IPrinter, IScanner

        }
    }
}


// =====================================================================
// 0. CONSTRUCTORS
// =====================================================================
// A constructor runs AUTOMATICALLY when we write "new Book(...)".
//   Default constructor       -> no parameters
//   Parameterized constructor -> takes values
//   Overloaded constructors   -> many constructors, different parameters
//   Constructor chaining      -> ": this(...)" calls ANOTHER constructor in the SAME class
// =====================================================================

namespace Week5.ConstructorTopic
{
    public static class Demo
    {
        public static void Run()
        {
            Console.WriteLine("===== 0. Constructors (Book) =====");

            // Calls the DEFAULT constructor -> title "Unknown", pages 0
            Book b1 = new Book();

            // Calls the ONE-parameter constructor -> pages set to 100 by chaining
            Book b2 = new Book("C# Basics");

            // Calls the TWO-parameter constructor
            Book b3 = new Book("OOP in Depth", 350);

            b1.Show();
            b2.Show();
            b3.Show();

            Console.WriteLine();
        }
    }

    public class Book
    {
        private string title;
        private int pages;

        // DEFAULT CONSTRUCTOR: no parameters, gives safe starting values
        public Book()
        {
            title = "Unknown";
            pages = 0;
            Console.WriteLine("[Book()] default constructor");
        }

        // CHAINING: ": this(title, 100)" first runs the 2-parameter constructor below,
        // then runs this body
        public Book(string title) : this(title, 100)
        {
            Console.WriteLine("[Book(title)] used 100 as default pages");
        }

        // PARAMETERIZED CONSTRUCTOR: this.title = field, title = parameter
        public Book(string title, int pages)
        {
            this.title = title;
            this.pages = pages;
            Console.WriteLine($"[Book(title, pages)] {title}");
        }

        // Prints the object's data
        public void Show()
        {
            Console.WriteLine($"Book: {title}, Pages: {pages}");
        }
    }
}


// =====================================================================
// 1. ENCAPSULATION
// =====================================================================
//
// ENCAPSULATION
// - Keep the data (fields) PRIVATE inside the class.
// - Give access only through PUBLIC properties and methods.
// - The class decides what is allowed. Bad values are stopped.
// - Real life: an ATM. You use the buttons, the machine checks your request.
//
// ACCESS MODIFIERS
// public -> anyone can use it
// private -> only code INSIDE this class can use it
// protected -> this class AND its child classes (see Inheritance)
// internal -> anywhere in the same project
//
// PROPERTY
// - Looks like a field from outside, but works like a method.
// - get -> runs when we READ the value
// - set -> runs when we WRITE the value ("value" is the new value)
//
// get only -> read-only from outside (set once in constructor)
// private set -> outside can read, but only THIS class can change it
// =====================================================================

namespace Week5.EncapsulationTopic
{
    public static class Demo
    {
        public static void Run()
        {
            Console.WriteLine("===== 1. Encapsulation =====");

            Student student = new Student("S-101", 60);        // Calls Student constructor -> rollNo="S-101", marks=60



            Console.WriteLine($"Roll No: {student.RollNo}, Marks: {student.Marks}"); // Reads via get -> S-101, 60

            student.AddMarks(20); // valid                      // 60 + 20 = 80, passes the 0-100 check
            student.AddMarks(50); // rejected - goes above 100  // 80 + 50 = 130 -> setter rejects, stays 80
            student.AddMarks(-5); // rejected - negative        // AddMarks stops it before the setter

            Console.WriteLine($"Final Marks: {student.Marks}"); // Prints 80

            // COMPILE ERRORS if uncommented:
            // student.marks = 100; // marks is private
            // student.Marks = 100; // set is private
            // student.RollNo = "X"; // RollNo has no set

            Console.WriteLine();
        }

        // ---------------- NEW PROGRAM: BankAccount ----------------
        // balance is PRIVATE. Money changes ONLY through Deposit() and Withdraw(),
        // which check the rules. Balance property has only get -> read-only.
        public static void Run2()
        {
            Console.WriteLine("===== 1. Encapsulation (BankAccount) =====");

            // Constructor sets owner and opening balance 1000
            BankAccount account = new BankAccount("Sita", 1000);

            // Valid: 1000 + 500 = 1500
            account.Deposit(500);

            // Valid: 1500 - 200 = 1300
            account.Withdraw(200);

            // Rejected: not enough money (1300 < 5000)
            account.Withdraw(5000);

            // Rejected: deposit must be more than 0
            account.Deposit(-100);

            // Read-only access through the property -> 1300
            Console.WriteLine($"{account.Owner}'s final balance: Rs. {account.Balance}");

            // COMPILE ERRORS if uncommented:
            // account.balance = 999999;   // balance is private
            // account.Balance = 999999;   // Balance has no set

            Console.WriteLine();
        }
    }

    public class Student
    {
        private string rollNo; // hidden                       // Field: only Student can touch it
        private int marks; // hidden                           // Field: only Student can touch it

        // get only -> read-only from outside
        public string RollNo
        {
            get { return rollNo; }                             // Returns the private field
        }

        // anyone can read, only this class can change (with a check)
        public int Marks
        {
            get { return marks; }                              // Returns the private field
            private set
            {
                if (value < 0 || value > 100)                  // Validation: only 0-100 allowed
                {
                    Console.WriteLine($"Marks {value} rejected. Must be 0 - 100.");
                    return;                                    // Leave without changing marks
                }
                marks = value;                                 // Value is OK -> save it
            }
        }

        public Student(string rollNo, int marks)              // CONSTRUCTOR: runs on "new Student(...)"
        {
            this.rollNo = rollNo;                              // this.rollNo = field, rollNo = parameter
            Marks = marks; // goes through the setter check    // Uses property so the 0-100 check runs
        }

        public void AddMarks(int extra)                        // Method: the only public way to change marks
        {
            if (extra <= 0)                                    // Block zero or negative values
            {
                Console.WriteLine($"Cannot add {extra}. Must be more than 0.");
                return;
            }
            Marks = marks + extra;                             // Setter checks the new total
        }
    }

    public class BankAccount
    {
        // Hidden data
        private string owner;
        private double balance;

        // Read-only properties: outside can read, not write
        public string Owner { get { return owner; } }
        public double Balance { get { return balance; } }

        // CONSTRUCTOR: sets starting values; negative opening balance becomes 0
        public BankAccount(string owner, double openingBalance)
        {
            this.owner = owner;
            balance = openingBalance < 0 ? 0 : openingBalance;
        }

        // Adds money only if the amount is positive
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine($"Deposit {amount} rejected. Must be more than 0.");
                return;
            }
            balance += amount;
            Console.WriteLine($"Deposited {amount}. Balance: {balance}");
        }

        // Takes money only if the amount is positive AND there is enough balance
        public void Withdraw(double amount)
        {
            if (amount <= 0 || amount > balance)
            {
                Console.WriteLine($"Withdraw {amount} rejected. Balance is {balance}.");
                return;
            }
            balance -= amount;
            Console.WriteLine($"Withdrew {amount}. Balance: {balance}");
        }
    }
}


// =====================================================================
// 2. INHERITANCE
// =====================================================================
//
// INHERITANCE
// - A child class gets the fields, properties and methods of a parent.
// - Write common code ONCE in the parent, reuse it in every child.
// - "is-a" relationship: Manager IS AN Employee.
//
// class Manager : Employee // ":" means "inherits from"
//
// CONSTRUCTORS
// - The parent constructor runs FIRST, then the child constructor.
// - Use ": base(...)" to send values to the parent constructor.
//
// TYPES OF INHERITANCE IN C#
// Single -> Manager : Employee
// Multilevel -> SeniorManager : Manager : Employee
// Hierarchical -> Manager : Employee and Developer : Employee
// Multiple -> NOT allowed with classes (use interfaces instead).
// =====================================================================

namespace Week5.InheritanceTopic
{
    public static class Demo
    {
        public static void Run()
        {
            Console.WriteLine("===== 2. Inheritance =====");

            Manager manager = new Manager("Anita", 8);         // Employee ctor runs first, then Manager ctor
            Developer dev = new Developer("Bikash", "C#");     // Employee ctor runs first, then Developer ctor

            // Work() is written only in Employee, but both children can use it.
            manager.Work();                                    // Inherited from Employee
            manager.DisplayInfo();                             // Manager's override -> Name + Team Size

            Console.WriteLine();

            dev.Work();                                        // Inherited from Employee
            dev.DisplayInfo();                                 // Developer's override -> Name + Language

            Console.WriteLine();
        }

        // ---------------- NEW PROGRAM: Vehicle ----------------
        // Vehicle (parent)
        //   ├── Car  : Vehicle            (single / hierarchical)
        //   │     └── ElectricCar : Car   (multilevel)
        //   └── Bike : Vehicle            (hierarchical)
        // Constructor order for new ElectricCar(...):
        //   Vehicle ctor -> Car ctor -> ElectricCar ctor   (top parent FIRST)
        public static void Run2()
        {
            Console.WriteLine("===== 2. Inheritance (Vehicle) =====");

            // Vehicle ctor runs first, then Car ctor
            Car car = new Car("Toyota", 4);
            // Start() is inherited from Vehicle
            car.Start();
            // Car's override
            car.ShowInfo();
            Console.WriteLine();

            // Vehicle ctor runs first, then Bike ctor
            Bike bike = new Bike("Honda", true);
            bike.Start();
            bike.ShowInfo();
            Console.WriteLine();

            // Multilevel: Vehicle ctor -> Car ctor -> ElectricCar ctor
            ElectricCar tesla = new ElectricCar("Tesla", 4, 75);
            tesla.Start();
            tesla.ShowInfo();

            Console.WriteLine();
        }
    }

    public class Employee                                      // PARENT class
    {
        public string Name { get; set; }                       // Auto-property: shared by all children

        public Employee(string name)                           // PARENT CONSTRUCTOR
        {
            Name = name;                                       // Set the common data
            Console.WriteLine($"[Employee constructor] {name}"); // Shows it runs FIRST
        }

        public void Work()                                     // Written once, reused by every child
        {
            Console.WriteLine($"{Name} is working.");
        }

        // virtual -> children MAY change this method.
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}");
        }
    }

    public class Manager : Employee                            // CHILD: Manager IS AN Employee
    {
        private int teamSize;                                  // Extra data only Manager has

        public Manager(string name, int teamSize) : base(name) // CHILD CONSTRUCTOR: base(name) sends name to Employee
        {
            this.teamSize = teamSize;                          // Then set Manager's own field
            Console.WriteLine("[Manager constructor]");        // Runs SECOND
        }

        public override void DisplayInfo()                     // Replace parent's version
        {
            base.DisplayInfo(); // reuse the parent's code     // Prints "Name: ..."
            Console.WriteLine($"Team Size: {teamSize}");       // Then adds Manager info
        }
    }

    public class Developer : Employee                          // CHILD: Developer IS AN Employee
    {
        private string language;                               // Extra data only Developer has

        public Developer(string name, string language) : base(name) // CHILD CONSTRUCTOR: calls Employee(name) first
        {
            this.language = language;                          // Then set Developer's own field
            Console.WriteLine("[Developer constructor]");      // Runs SECOND
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();                                // Prints "Name: ..."
            Console.WriteLine($"Language: {language}");        // Then adds Developer info
        }
    }

    // PARENT: common data and behaviour for every vehicle
    public class Vehicle
    {
        public string Brand { get; set; }

        // PARENT CONSTRUCTOR: always runs first
        public Vehicle(string brand)
        {
            Brand = brand;
            Console.WriteLine($"[Vehicle constructor] {brand}");
        }

        // Written once, every child can use it
        public void Start()
        {
            Console.WriteLine($"{Brand} engine started.");
        }

        // virtual -> children may replace it
        public virtual void ShowInfo()
        {
            Console.WriteLine($"Brand: {Brand}");
        }
    }

    // CHILD: Car IS A Vehicle
    public class Car : Vehicle
    {
        private int doors;

        // base(brand) sends brand to the Vehicle constructor first
        public Car(string brand, int doors) : base(brand)
        {
            this.doors = doors;
            Console.WriteLine("[Car constructor]");
        }

        // Reuse parent's output with base.ShowInfo(), then add Car info
        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Doors: {doors}");
        }
    }

    // CHILD: Bike IS A Vehicle
    public class Bike : Vehicle
    {
        private bool hasCarrier;

        // base(brand) sends brand to the Vehicle constructor first
        public Bike(string brand, bool hasCarrier) : base(brand)
        {
            this.hasCarrier = hasCarrier;
            Console.WriteLine("[Bike constructor]");
        }

        // Reuse parent's output, then add Bike info
        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Has carrier: {hasCarrier}");
        }
    }

    // GRANDCHILD: ElectricCar IS A Car, which IS A Vehicle (multilevel)
    public class ElectricCar : Car
    {
        private int batteryKwh;

        // base(brand, doors) calls the Car constructor, which calls Vehicle's
        public ElectricCar(string brand, int doors, int batteryKwh) : base(brand, doors)
        {
            this.batteryKwh = batteryKwh;
            Console.WriteLine("[ElectricCar constructor]");
        }

        // base.ShowInfo() here runs Car's version (Brand + Doors)
        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Battery: {batteryKwh} kWh");
        }
    }
}


// =====================================================================
// 3. POLYMORPHISM
// =====================================================================
//
// POLYMORPHISM = "many forms"
//
// A) COMPILE-TIME -> METHOD OVERLOADING
// - SAME method name, DIFFERENT parameters, in the SAME class.
// - Parameters must differ in number, type or order.
// - Return type alone is NOT enough.
//
// Add(2, 3) -> Add(int, int)
// Add(2, 3, 4) -> Add(int, int, int)
// Add(2.5, 1.5) -> Add(double, double)
//
// B) RUN-TIME -> METHOD OVERRIDING
// - Parent has a virtual method. Child replaces it with override.
// - A PARENT variable can hold a CHILD object: Bird b = new Penguin();
// - b.Fly() runs the CHILD's version (decided at run time).
// - A method that is NOT virtual cannot be overridden.
//
// Overloading | Overriding
// --------------------------------|----------------------------------
// Same class | Parent and child class
// Different parameters | Same parameters
// No keyword needed | virtual + override
// Compile time | Run time
// =====================================================================

namespace Week5.PolymorphismTopic
{
    public static class Demo
    {
        public static void RunOverloading()
        {
            Console.WriteLine("===== 3A. Overloading =====");

            Calculator calc = new Calculator();                // No constructor written -> C# uses the default one
            Console.WriteLine(calc.Add(2, 3));                 // Picks Add(int, int)       -> 5
            Console.WriteLine(calc.Add(2, 3, 4));              // Picks Add(int, int, int)  -> 9
            Console.WriteLine(calc.Add(2.5, 1.5));             // Picks Add(double, double) -> 4

            Console.WriteLine();
        }

        public static void RunOverriding()
        {
            Console.WriteLine("===== 3B. Overriding =====");

            // Parent variable, child objects. Same call, different output.
            List<Bird> birds = new List<Bird> { new Bird(), new Penguin(), new Sparrow() }; // One list of Bird holds all 3

            foreach (Bird b in birds)                          // Loop through each bird
            {
                b.Fly(); // Penguin -> own version, Sparrow -> parent's version
                b.Eat(); // not virtual -> always the parent's version
            }

            Console.WriteLine();
        }

        // ---------------- NEW PROGRAM: AreaCalculator (Overloading) ----------------
        // Same name Area(), different parameters. Compiler picks by the arguments.
        public static void RunOverloading2()
        {
            Console.WriteLine("===== 3A. Overloading (AreaCalculator) =====");

            // No constructor written -> C# gives a default one
            AreaCalculator area = new AreaCalculator();

            // One int -> square: 5 * 5 = 25
            Console.WriteLine($"Square:    {area.Area(5)}");

            // Two ints -> rectangle: 4 * 6 = 24
            Console.WriteLine($"Rectangle: {area.Area(4, 6)}");

            // One double -> circle: PI * 2 * 2 = 12.57
            Console.WriteLine($"Circle:    {area.Area(2.0):F2}");

            Console.WriteLine();
        }

        // ---------------- NEW PROGRAM: Instrument (Overriding) ----------------
        // Instrument variable holds Guitar/Drum/Flute. Play() runs the REAL object's version.
        public static void RunOverriding2()
        {
            Console.WriteLine("===== 3B. Overriding (Instrument) =====");

            // Parent-type array holding child objects
            Instrument[] band = { new Guitar(), new Drum(), new Flute() };

            // Same call Play() -> different output for each real object
            // Tune() is not virtual -> always the parent's version
            foreach (Instrument i in band)
            {
                i.Play();
                i.Tune();
            }

            Console.WriteLine();
        }
    }

    public class Calculator
    {
        public int Add(int a, int b) { return a + b; }         // Version 1: two ints
        public int Add(int a, int b, int c) { return a + b + c; } // Version 2: three ints
        public double Add(double a, double b) { return a + b; } // Version 3: two doubles


        // public int Add (int x , int y) {

        // return x + y;



        // }

        // compile error: only the return type is different.
        // public double Add(int a, int b) { return a + b; }
    }

    public class Bird                                          // PARENT
    {
        public virtual void Fly()                              // virtual -> children may override
        {
            Console.WriteLine($"{GetType().Name}: Bird flies in the sky"); // GetType().Name = real object's class name
        }

        // NOT virtual -> children CANNOT override this.
        public void Eat()
        {
            Console.WriteLine($"{GetType().Name}: Bird eats food");
        }
    }

    public class Penguin : Bird                                // CHILD
    {
        public override void Fly()                             // Replaces Bird's Fly()
        {
            Console.WriteLine("Penguin: I cannot fly, I swim");
        }

        // compile error: Eat is not virtual.
        // public override void Eat() { }
    }

    public class Sparrow : Bird
    {
        // No override. Uses Bird's Fly(). Overriding is OPTIONAL.
    }

    public class AreaCalculator
    {
        // Square: one side
        public int Area(int side) { return side * side; }

        // Rectangle: length and width
        public int Area(int length, int width) { return length * width; }

        // Circle: radius as double (different TYPE makes it a new overload)
        public double Area(double radius) { return Math.PI * radius * radius; }
    }

    // PARENT
    public class Instrument
    {
        // virtual -> children may give their own sound
        public virtual void Play()
        {
            Console.WriteLine($"{GetType().Name}: plays some music");
        }

        // NOT virtual -> same for everyone
        public void Tune()
        {
            Console.WriteLine($"{GetType().Name}: tuning...");
        }
    }

    // Replaces Instrument's Play()
    public class Guitar : Instrument
    {
        public override void Play() { Console.WriteLine("Guitar: strum strum"); }
    }

    // Replaces Instrument's Play()
    public class Drum : Instrument
    {
        public override void Play() { Console.WriteLine("Drum: boom boom"); }
    }

    // No override -> uses Instrument's Play()
    public class Flute : Instrument
    {
    }
}


// =====================================================================
// 4. KEYWORDS: virtual, override, base, sealed, new, protected
// =====================================================================
//
// KEYWORD | MEANING
// -----------------|------------------------------------------------
// virtual | "Children MAY override me."
// override | "I am replacing the parent's virtual method."
// base | Call the parent's constructor or method.
// sealed (class) | "No one can inherit from me." (e.g. string)
// sealed override | "Children BELOW me cannot override this again."
// protected | Visible to this class + child classes only.
//
// override vs new
// Animal a = new Dog();
// override -> a.Speak() runs Dog's version (real object decides)
// new -> a.Speak() runs Animal's version (variable type decides)
// =====================================================================

namespace Week5.KeywordsTopic
{
    public static class Demo
    {
        public static void Run()
        {
            Console.WriteLine("===== 4. Keywords =====");

            Shape circle = new Circle();                       // Circle ctor sets name = "Circle"
            Shape colorCircle = new ColorCircle();             // Circle ctor runs, then ColorCircle ctor sets name = "Color Circle"
            circle.Draw();                                     // "Drawing a Circle with radius"
            colorCircle.Draw(); // still Circle's Draw (sealed) // "Drawing a Color Circle with radius"
            new Square().Draw();                               // Square has no override -> Shape's Draw: "Drawing a Square"

            Console.WriteLine("-- override vs new --");
            Animal dog = new Dog();                            // Variable type Animal, real object Dog
            Animal cat = new Cat();                            // Variable type Animal, real object Cat
            dog.Speak(); // Dog barks -> real object decides
            cat.Speak(); // Animal sound -> variable type decides
            new Cat().Speak(); // Cat meows -> variable is Cat

            Console.WriteLine();
        }

        // ---------------- NEW PROGRAM: Device + Teacher ----------------
        // Device -> Phone -> SmartPhone
        //   protected batteryLevel : the classes can use it, Demo cannot
        //   Phone uses "sealed override" on PowerOn() -> SmartPhone cannot override it
        //   SmartPhone is a "sealed class" -> nobody can inherit from it
        // Person -> Teacher
        //   override Introduce() -> real object decides
        //   new      Greet()     -> variable type decides
        public static void Run2()
        {
            Console.WriteLine("===== 4. Keywords (Device, Teacher) =====");

            // Phone's sealed PowerOn runs for both
            Device phone = new Phone();
            Device smart = new SmartPhone();
            phone.PowerOn();
            smart.PowerOn();

            // SmartPhone overrides ShowBattery (allowed, it is not sealed)
            smart.ShowBattery();

            // COMPILE ERROR: batteryLevel is protected
            // Console.WriteLine(phone.batteryLevel);

            Console.WriteLine("-- override vs new --");

            Person p = new Teacher();

            // override -> Teacher's version: "I am a teacher"
            p.Introduce();

            // new -> variable is Person, so Person's version: "Hello"
            p.Greet();

            // Variable is Teacher -> Teacher's version: "Good morning, class"
            new Teacher().Greet();

            Console.WriteLine();
        }
    }

    public class Shape
    {
        protected string name = "Shape"; // children can use, outside cannot

        public virtual void Draw()
        {
            Console.WriteLine($"Drawing a {name}");
        }
    }

    public class Circle : Shape
    {

        public Circle() { name = "Circle"; }                   // CONSTRUCTOR (no parameters): can change protected field

        // sealed override -> no further override below Circle.
        public sealed override void Draw()
        {
            Console.WriteLine($"Drawing a {name} with radius");
        }
    }

    public class ColorCircle : Circle
    {
        public ColorCircle() { name = "Color Circle"; }        // CONSTRUCTOR: Circle() runs first, then this overwrites name

        // compile error: Draw is sealed in Circle.
        // public override void Draw() { }
    }

    public sealed class Square : Shape                         // sealed -> no class can inherit Square
    {
        public Square() { name = "Square"; }                   // CONSTRUCTOR: sets the protected field
    }

    // compile error: cannot inherit from sealed class Square.
    // public class BigSquare : Square { }

    public class Animal
    {
        public virtual void Speak() { Console.WriteLine("Animal makes a sound"); }
    }

    public class Dog : Animal
    {
        public override void Speak() { Console.WriteLine("Dog barks"); } // override -> replaces Animal's version
    }

    public class Cat : Animal
    {
        public new void Speak() { Console.WriteLine("Cat meows"); } // new -> hides, does NOT replace Animal's version
    }

    public class Device
    {
        // protected -> visible in this class and children only
        protected int batteryLevel = 100;

        public virtual void PowerOn()
        {
            Console.WriteLine("Device powering on");
        }

        public virtual void ShowBattery()
        {
            Console.WriteLine($"Battery: {batteryLevel}%");
        }
    }

    public class Phone : Device
    {
        // CONSTRUCTOR: child can change the protected field
        public Phone() { batteryLevel = 80; }

        // sealed override -> no class below Phone can override PowerOn again
        public sealed override void PowerOn()
        {
            Console.WriteLine($"{GetType().Name} powering on with {batteryLevel}% battery");
        }
    }

    // sealed class -> "public class X : SmartPhone" is a compile error
    public sealed class SmartPhone : Phone
    {
        // Phone() runs first (80), then this sets 95
        public SmartPhone() { batteryLevel = 95; }

        // Allowed: ShowBattery is still virtual
        // base.ShowBattery() reuses Device's line, then we add more
        public override void ShowBattery()
        {
            base.ShowBattery();
            Console.WriteLine("Battery saver: ON");
        }

        // COMPILE ERROR: PowerOn is sealed in Phone
        // public override void PowerOn() { }
    }

    // COMPILE ERROR: SmartPhone is sealed
    // public class FoldPhone : SmartPhone { }

    public class Person
    {
        public virtual void Introduce() { Console.WriteLine("I am a person"); }
        public void Greet() { Console.WriteLine("Hello"); }
    }

    public class Teacher : Person
    {
        // override -> replaces Person's Introduce
        public override void Introduce() { Console.WriteLine("I am a teacher"); }

        // new -> hides Person's Greet only when the variable type is Teacher
        public new void Greet() { Console.WriteLine("Good morning, class"); }
    }
}


// =====================================================================
// 5. ABSTRACTION
// =====================================================================
//
// ABSTRACTION
// - Show only WHAT an object can do. Hide HOW it does it.
// - Real life: you tap "Pay". You do not care how the bank moves the money.
//
// ABSTRACT CLASS
// - CANNOT create an object of it: new Payment() -> compile error
// - Can have abstract methods (no body, child MUST write it)
// and concrete methods (with body, child gets it for free).
// - Can have fields, properties and constructors.
//
// public abstract void Pay(double amount); // no { }, ends with ;
//
// abstract vs virtual
// abstract -> NO body. Child MUST override.
// virtual -> HAS body. Child MAY override.
//
// ABSTRACT CLASS vs INTERFACE (short)
// Abstract class | Interface
// ----------------------------------|------------------------------------
// Can have fields + constructors | No fields, no constructors
// A class inherits only ONE | A class can implement MANY
// =====================================================================

namespace Week5.AbstractionTopic
{
    public static class Demo
    {
        public static void Run()
        {
            // Console.WriteLine("===== 5. Abstraction =====");

            // // compile error: cannot create an abstract class.
            // // Payment p = new Payment();

            // // A Payment VARIABLE can hold any child.
            // Payment[] payments = { new CashPayment(), new EsewaPayment() };

            // foreach (Payment p in payments)
            // {
            // p.Pay(500);
            // p.PrintReceipt();
            // }

            // Console.WriteLine();

            Notification notification = new Notification();    // Default constructor (none written)
            notification.NotifyViaEmail();                     // From IEmailService
            notification.NotifyViaSMS();                       // From ISMSService
        }

        // ---------------- NEW PROGRAM: Delivery + Printer ----------------
        // abstract class Delivery:
        //   - cannot do "new Delivery()"
        //   - abstract CalculateCost() -> every child MUST write it
        //   - normal Track()           -> every child gets it for free
        //   - HAS a constructor (abstract classes can have one)
        // interfaces: a contract. OfficeMachine promises to Print AND Scan.
        public static void Run2()
        {
            Console.WriteLine("===== 5. Abstraction (Delivery, Printer) =====");

            // COMPILE ERROR: cannot create an abstract class
            // Delivery d = new Delivery("X");

            // Parent-type array holding concrete children
            Delivery[] orders = { new BikeDelivery("PKG-1"), new DroneDelivery("PKG-2") };

            // Each child calculates cost its own way; Track() is shared
            foreach (Delivery d in orders)
            {
                Console.WriteLine($"{d.PackageId} cost for 10 km: Rs. {d.CalculateCost(10)}");
                d.Track();
            }

            Console.WriteLine("-- interfaces --");

            // One object, two contracts
            OfficeMachine machine = new OfficeMachine();
            machine.Print("Report.pdf");
            machine.Scan("Photo.jpg");

            // An interface variable sees ONLY that interface's methods
            IPrinter printer = machine;
            printer.Print("Invoice.pdf");
            // COMPILE ERROR: IPrinter has no Scan
            // printer.Scan("x");

            Console.WriteLine();
        }
    }

    public abstract class Payment                              // abstract -> cannot do "new Payment()"
    {
        public abstract void Pay(double amount); // child MUST write this

        public void PrintReceipt() // every child gets this
        {
            Console.WriteLine("Receipt printed.");
        }
    }

    public class CashPayment : Payment
    {
        public override void Pay(double amount)                // Must write Pay, or compile error
        {
            Console.WriteLine("Paid by cash ");
        }
    }

    public class EsewaPayment : Payment
    {
        public override void Pay(double amount)
        {
            Console.WriteLine($"Paid Rs. {amount} using eSewa.");
        }
    }

    //interface

    public interface IEmailService                             // Interface = a contract: only method names, no body
    {
        void NotifyViaEmail();

    }

    public interface ISMSService
    {
        void NotifyViaSMS();
    }


    public class Notification : ISMSService, IEmailService     // One class can implement MANY interfaces
    {
        public void NotifyViaEmail()                           // Must write every method from the contract
        {
            Console.WriteLine("Notifications send Via Email");
        }

        public void NotifyViaSMS()
        {
            Console.WriteLine("Notifications send Via SMS");
        }
    }

    public abstract class Delivery
    {
        public string PackageId { get; }

        // Abstract classes CAN have constructors; children call them with base(...)
        protected Delivery(string packageId)
        {
            PackageId = packageId;
        }

        // No body -> child MUST override
        public abstract double CalculateCost(double km);

        // Has body -> child gets it for free
        public void Track()
        {
            Console.WriteLine($"Tracking {PackageId} ({GetType().Name})");
        }
    }

    // Rs. 20 per km
    public class BikeDelivery : Delivery
    {
        public BikeDelivery(string packageId) : base(packageId) { }

        public override double CalculateCost(double km) { return km * 20; }
    }

    // Rs. 50 per km + Rs. 100 fixed fee
    public class DroneDelivery : Delivery
    {
        public DroneDelivery(string packageId) : base(packageId) { }

        public override double CalculateCost(double km) { return km * 50 + 100; }
    }

    // Contract 1: anything that can print
    public interface IPrinter
    {
        void Print(string file);
    }

    // Contract 2: anything that can scan
    public interface IScanner
    {
        void Scan(string file);
    }

    // Implements BOTH interfaces -> must write every method from both
    public class OfficeMachine : IPrinter, IScanner
    {
        public void Print(string file) { Console.WriteLine($"Printing {file}"); }
        public void Scan(string file) { Console.WriteLine($"Scanning {file}"); }
    }
}
