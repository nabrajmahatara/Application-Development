public class Program
{
    public static void Main()
    {
        Console.WriteLine("Task 1");
        // object
        var account = new BankAccount("AC-1001", 5000);
        Console.WriteLine($"Account Number: {account.AccountNumber}");
        account.Deposit(2000);
        account.Withdraw(1500);
        Console.WriteLine($"Remaining Balance: {account.Balance}");
        Console.WriteLine();

        Console.WriteLine("Task 2");
        // object
        var car = new Car("Toyota", 120, 5);
        car.Start();
        car.DisplayInfo();
        car.Stop();
        // object
        var motorcycle = new Motorcycle("Yamaha", 140, 150);
        motorcycle.Start();
        motorcycle.DisplayInfo();
        motorcycle.Stop();
        Console.WriteLine();

        Console.WriteLine("Task 3");
        // object
        var printer = new Printer();
        printer.Print("Hello");
        printer.Print(10);
        printer.Print("Hi", 2);
        // object
        var nepaliTeacher = new NepaliTeacher("Ram");
        nepaliTeacher.Teaching();
        nepaliTeacher.SalaryInfo();
        // object
        var englishTeacher = new EnglishTeacher("Sita");
        englishTeacher.Teaching();
        englishTeacher.SalaryInfo();
        Console.WriteLine();

        Console.WriteLine("Task 4");
        // object
        var abstractCar = new AbstractCar();
        abstractCar.Display();
        abstractCar.StartEngine();
        abstractCar.StopEngine();
        // object
        var bike = new AbstractBike();
        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
        Console.WriteLine();

        Console.WriteLine("Task 5");
        // object
        var store = new ElectronicsStore();
        // object
        var laptop = new Laptop("Dell", 85000);
        // object
        var smartphone = new Smartphone("Samsung", 45000);
        store.AddDevice(laptop);
        store.AddDevice(smartphone);
        store.ShowAllDeviceDetails();
    }
}

// Task 1
public class BankAccount
{
    // instance
    private string accountNumber;
    // instance
    private double balance;

    // instance
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // instance
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value <= 0)
            {
                return;
            }
            balance = value;
        }
    }

    // constructor
    public BankAccount(string accountNumber, double openingBalance)
    {
        this.accountNumber = accountNumber;
        Balance = openingBalance;
    }

    // method
    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be more than 0.");
            return;
        }
        balance += amount;
    }

    // method
    public void Withdraw(double amount)
    {
        if (amount <= 0 || amount >= balance)
        {
            Console.WriteLine("Withdraw amount is not valid.");
            return;
        }
        balance -= amount;
    }
}

// Task 2
public class Vehicle
{
    // instance
    public string Brand { get; set; }
    // instance
    public int Speed { get; private set; }

    // constructor
    public Vehicle(string brand, int speed)
    {
        Brand = brand;
        Speed = speed;
    }

    // method
    public void Start()
    {
        Console.WriteLine($"{Brand} started.");
    }

    // method
    public void Stop()
    {
        Speed = 0;
        Console.WriteLine($"{Brand} stopped.");
    }

    // method
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}, Speed: {Speed}");
    }
}

// inheritance
public class Car : Vehicle
{
    // instance
    public int Seats { get; }

    // constructor
    public Car(string brand, int speed, int seats) : base(brand, speed)
    {
        Seats = seats;
    }

    // method
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Seats: {Seats}");
    }
}

// inheritance
public class Motorcycle : Vehicle
{
    // instance
    public int EngineCc { get; }

    // constructor
    public Motorcycle(string brand, int speed, int engineCc) : base(brand, speed)
    {
        EngineCc = engineCc;
    }

    // method
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Engine: {EngineCc} cc");
    }
}

// Task 3
public class Printer
{
    // method
    public void Print(string message)
    {
        Console.WriteLine(message);
    }

    // method
    public void Print(int number)
    {
        Console.WriteLine(number);
    }

    // method
    public void Print(string message, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(message);
        }
    }
}

public class Teacher
{
    // instance
    public string Name { get; }

    // constructor
    public Teacher(string name)
    {
        Name = name;
    }

    // method
    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // method
    public void SalaryInfo()
    {
        Console.WriteLine($"{Name}: Salary is paid monthly.");
    }
}

// inheritance
public class NepaliTeacher : Teacher
{
    // constructor
    public NepaliTeacher(string name) : base(name) { }

    // method
    public override void Teaching()
    {
        Console.WriteLine("Teacher teaches in Nepali");
    }
}

// inheritance
public class EnglishTeacher : Teacher
{
    // constructor
    public EnglishTeacher(string name) : base(name) { }
}

// Task 4
public abstract class AbstractVehicle
{
    // method
    public abstract void StartEngine();

    // method
    public abstract void StopEngine();

    // method
    public void Display()
    {
        Console.WriteLine("This is a vehicle");
    }
}

// inheritance
public class AbstractCar : AbstractVehicle
{
    // method
    public override void StartEngine()
    {
        Console.WriteLine("Car engine started.");
    }

    // method
    public override void StopEngine()
    {
        Console.WriteLine("Car engine stoppped.");
    }
}

// inheritance
public class AbstractBike : AbstractVehicle
{
    // method
    public override void StartEngine()
    {
        Console.WriteLine("Bike engine started.");
    }

    // method
    public override void StopEngine()
    {
        Console.WriteLine("Bike engine stopped.");
    }
}

// Task 5
public abstract class ElectronicDevice
{
    // instance
    private string brand;
    // instance
    private double price;

    // instance
    public string Brand
    {
        get { return brand; }
    }

    // instance
    public double Price
    {
        get { return price; }
    }

    // constructor
    protected ElectronicDevice(string brand, double price)
    {
        this.brand = brand;
        this.price = price;
    }

    // method
    public abstract void ShowInfo();
}

// inheritance
public class Laptop : ElectronicDevice
{
    // constructor
    public Laptop(string brand, double price) : base(brand, price) { }

    // method
    public void TurnOnBattery()
    {
        Console.WriteLine($"{Brand} laptop battery turned on.");
    }

    // method
    public override void ShowInfo()
    {
        Console.WriteLine($"Laptop - Brand: {Brand}, Price: {Price}");
    }
}

// inheritance
public class Smartphone : ElectronicDevice
{
    // constructor
    public Smartphone(string brand, double price) : base(brand, price) { }

    // method
    public void EnableCamera()
    {
        Console.WriteLine($"{Brand} smartphone camera enabled.");
    }

    // method
    public override void ShowInfo()
    {
        Console.WriteLine($"Smartphone - Brand: {Brand}, Price: {Price}");
    }
}

public class ElectronicsStore
{
    // instance
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    // method
    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
    }

    // method
    public void RemoveDevice(ElectronicDevice device)
    {
        devices.Remove(device);
    }

    // method
    public void ShowAllDeviceDetails()
    {
        foreach (ElectronicDevice device in devices)
        {
            device.ShowInfo();
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone smartphone)
            {
                smartphone.EnableCamera();
            }
        }
    }
}
