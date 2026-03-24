namespace assig_oop04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
        Q01 :

// Static Binding vs Dynamic Binding

// Static Binding:
// - The method call is resolved at compile time.
// - It usually happens with method overloading.
// - The compiler knows exactly which method will be called.

// Example:
class MathExample
{
    public int Add(int a, int b)
    {
        return a + b;
    }

    public double Add(double a, double b)
    {
        return a + b;
    }
}

// Dynamic Binding:
// - The method call is resolved at runtime.
// - It usually happens with method overriding using virtual/override.
// - The method that runs depends on the object's actual type.

class Animal
{
    public virtual void Speak()
    {
        Console.WriteLine("Animal sound");
    }
}

class Dog : Animal
{
    public override void Speak()
    {
        Console.WriteLine("Dog barks");
    }
}

----------

Q02 :

// Method Overloading vs Method Overriding

// Method Overloading:
// - Same method name.
// - Different parameter list (type or number).
// - Happens in the same class.
// - Compile-time polymorphism.

class Calculator
{
    public int Sum(int a, int b)
    {
        return a + b;
    }

    public int Sum(int a, int b, int c)
    {
        return a + b + c;
    }
}


// Method Overriding:
// - Same method name and same parameters.
// - Happens in inheritance (child class overrides parent method).
// - Runtime polymorphism.

class Animal
{
    public virtual void Speak()
    {
        Console.WriteLine("Animal sound");
    }
}

class Cat : Animal
{
    public override void Speak()
    {
        Console.WriteLine("Cat meows");
    }
}

----------

Q03 :

// Keywords used for Method Overriding

// virtual
// - Used in the base class method.
// - Allows child classes to override it.

class BaseClass
{
    public virtual void Show()
    {
        Console.WriteLine("Base method");
    }
}


// override
// - Used in the child class.
// - Provides a new implementation of the virtual method.

class ChildClass : BaseClass
{
    public override void Show()
    {
        Console.WriteLine("Child method");
    }
}


// base
// - Used inside the child class to call the parent implementation.

class AnotherChild : BaseClass
{
    public override void Show()
    {
        base.Show();
        Console.WriteLine("Extra behavior");
    }
}

----------

Part 02 :

// Projector class

class Projector
{
    public void Start()
    {
        Console.WriteLine("Projector started.");
    }

    public void Stop()
    {
        Console.WriteLine("Projector stopped.");
    }
}


// Base Ticket class

class Ticket
{
    private static int counter = 0;

    public int TicketId { get; }

    public string MovieName { get; set; }

    protected decimal price;

    public decimal Price
    {
        get { return price; }
    }

    public decimal PriceAfterTax
    {
        get { return price * 1.14m; }
    }

    public Ticket(string movieName, decimal price)
    {
        counter++;
        TicketId = counter;
        MovieName = movieName;
        this.price = price;
    }

    // Virtual method for polymorphism
    public virtual void PrintTicket()
    {
        Console.WriteLine(
            "Ticket #" + TicketId +
            " | " + MovieName +
            " | Price: " + price +
            " EGP | After Tax: " + PriceAfterTax + " EGP"
        );
    }

    // Method Overloading
    public void SetPrice(decimal newPrice)
    {
        price = newPrice;
    }

    public void SetPrice(decimal basePrice, decimal multiplier)
    {
        price = basePrice * multiplier;
    }
}


// StandardTicket

class StandardTicket : Ticket
{
    public string SeatNumber { get; set; }

    public StandardTicket(string movie, decimal price, string seat)
        : base(movie, price)
    {
        SeatNumber = seat;
    }

    public override void PrintTicket()
    {
        base.PrintTicket();
        Console.WriteLine("  Seat: " + SeatNumber);
    }
}


// VIPTicket

class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }

    public decimal ServiceFee = 50;

    public VIPTicket(string movie, decimal price, bool lounge)
        : base(movie, price)
    {
        LoungeAccess = lounge;
    }

    public override void PrintTicket()
    {
        base.PrintTicket();

        string access = LoungeAccess ? "Yes" : "No";

        Console.WriteLine("  Lounge: " + access + " | Service Fee: " + ServiceFee + " EGP");
    }
}


// IMAXTicket

class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }

    public IMAXTicket(string movie, decimal price, bool is3D)
        : base(movie, price)
    {
        Is3D = is3D;
    }

    public override void PrintTicket()
    {
        base.PrintTicket();

        string val = Is3D ? "Yes" : "No";

        Console.WriteLine("  IMAX 3D: " + val);
    }
}


// Cinema class

class Cinema
{
    private Ticket[] tickets = new Ticket[20];

    private Projector projector = new Projector();

    public void OpenCinema()
    {
        Console.WriteLine("========== Cinema Opened ==========");
        projector.Start();
        Console.WriteLine();
    }

    public void CloseCinema()
    {
        Console.WriteLine();
        Console.WriteLine("========== Cinema Closed ==========");
        projector.Stop();
    }

    public void AddTicket(Ticket t)
    {
        for (int i = 0; i < tickets.Length; i++)
        {
            if (tickets[i] == null)
            {
                tickets[i] = t;
                break;
            }
        }
    }

    public void PrintAllTickets()
    {
        Console.WriteLine("========== All Tickets ==========");

        foreach (Ticket t in tickets)
        {
            if (t != null)
                t.PrintTicket();
        }
    }
}


// Utility class

static class TicketProcessor
{
    public static void ProcessTicket(Ticket t)
    {
        Console.WriteLine("========== Process Single Ticket ==========");
        t.PrintTicket();
    }
}


// Main Program

class Program
{
    static void Main()
    {
        Cinema cinema = new Cinema();

        cinema.OpenCinema();

        Ticket t1 = new StandardTicket("Inception", 120, "A-5");
        Ticket t2 = new VIPTicket("Avengers", 200, true);
        Ticket t3 = new IMAXTicket("Dune", 180, false);

        Console.WriteLine("========== SetPrice Test ==========");

        Console.WriteLine("Setting price directly: 150");
        t1.SetPrice(150);

        Console.WriteLine("Setting price with multiplier: 100 x 1.5 = 150");
        t1.SetPrice(100, 1.5m);

        cinema.AddTicket(t1);
        cinema.AddTicket(t2);
        cinema.AddTicket(t3);

        cinema.PrintAllTickets();

        Console.WriteLine();

        TicketProcessor.ProcessTicket(t2);

        cinema.CloseCinema();
    }
}
        */
        }
    }
}
