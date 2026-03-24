namespace assig_oop06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
               Q01 :

// Abstraction in OOP means hiding complex implementation details
// and exposing only the essential features of an object.

// Encapsulation means protecting data by restricting direct access
// and controlling it through methods or properties.

// Difference:
// Abstraction focuses on "what the object does".
// Encapsulation focuses on "how the data is protected".

// Real-world example:

// Car Example

// Abstraction:
// A driver uses the steering wheel, pedals, and gear.
// The driver does not need to know how the engine internally works.

// Encapsulation:
// The car engine components are hidden inside the engine system.
// The driver cannot directly modify them. They interact through controls.



----------

Q02 :

// Difference between Abstract Class and Interface

// 1. Implementation
// Abstract class can contain implemented methods.
// Interface cannot contain implementation (before C# 8).

// 2. Fields
// Abstract class can contain fields.
// Interface cannot contain fields.

// 3. Constructors
// Abstract class can have constructors.
// Interface cannot have constructors.

// 4. Inheritance
// A class can inherit only one abstract class.
// A class can implement multiple interfaces.


// When to choose:

// Use Abstract Class:
// When classes share common code and behavior.

// Use Interface:
// When different classes need to follow the same contract
// but may not share implementation.



----------

Q03 :

// a)
// No, you cannot write:
// Appliance a = new Appliance("LG");

// Because Appliance is an abstract class.
// Abstract classes cannot be instantiated directly.

// They must be inherited by another class.



// b)

// PowerConsumption()
// abstract method
// Must be implemented by every child class.

// Status()
// virtual method
// Has a default implementation but can be overridden.

// Label()
// concrete method
// Fully implemented in the base class and normally reused.



// c)

// If Status() is called on a Toaster object
// it returns "Standby"

// Because Toaster did not override Status()
// so it uses the base class implementation.



----------

Q04 :

// a)

// Partial Class:
// A class that is split across multiple files
// but compiled as one single class.

// Why split Calculator?
// - Better code organization
// - Separate logic (core functionality vs logging)
// - Easier team collaboration



// b)

// Partial Method:
// A method declared in one part of a partial class
// and optionally implemented in another part.

// If OnCalculated implementation is deleted
// the code still compiles.

// Because partial methods are optional.
// If no implementation exists, the compiler removes the call.



// c)

// Extension Method:
// A method that adds functionality to an existing type
// without modifying the original class.

// Three rules:

// 1. Must be inside a static class
// 2. Must be declared static
// 3. First parameter must use "this" keyword



// d)

// Code:

Calculator calc = new Calculator();
double result = calc.Add(19.5, 0.5);
Console.WriteLine(result.ToCurrency());

// Output:

// Log: result = 20
// $20.00



----------

Part 02 :

// Base abstract Ticket class

abstract class Ticket
{
   private static int counter = 0;

   public int TicketId { get; }

   public string MovieName { get; set; }

   protected decimal price;

   public bool IsBooked { get; private set; }

   protected Ticket(string movie, decimal price)
   {
       counter++;
       TicketId = counter;

       MovieName = movie;
       this.price = price;
   }

   public decimal Price => price;

   public abstract decimal CalculateFinalPrice();

   public virtual void Print()
   {
       Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Price: {Price} | Final: {CalculateFinalPrice()} | Booked: {(IsBooked ? "Yes" : "No")}");
   }

   public bool Book()
   {
       if (IsBooked) return false;
       IsBooked = true;
       return true;
   }

   public bool Cancel()
   {
       if (!IsBooked) return false;
       IsBooked = false;
       return true;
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

   public override decimal CalculateFinalPrice()
   {
       return price * 1.14m;
   }

   public override void Print()
   {
       Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {SeatNumber} | Price: {Price} | Final: {CalculateFinalPrice()} | Booked: {(IsBooked ? "Yes" : "No")}");
   }
}



// VIPTicket

class VIPTicket : Ticket
{
   public bool LoungeAccess { get; set; }

   public decimal Fee = 50;

   public VIPTicket(string movie, decimal price, bool lounge)
       : base(movie, price)
   {
       LoungeAccess = lounge;
   }

   public override decimal CalculateFinalPrice()
   {
       return (price + Fee) * 1.14m;
   }

   public override void Print()
   {
       Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | VIP | Lounge: {(LoungeAccess ? "Yes" : "No")} | Fee: {Fee} | Price: {Price} | Final: {CalculateFinalPrice()} | Booked: {(IsBooked ? "Yes" : "No")}");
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

   public override decimal CalculateFinalPrice()
   {
       decimal extra = Is3D ? 30 : 0;
       return (price + extra) * 1.14m;
   }

   public override void Print()
   {
       Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | IMAX | 3D: {(Is3D ? "Yes" : "No")} | Price: {Price} | Final: {CalculateFinalPrice()} | Booked: {(IsBooked ? "Yes" : "No")}");
   }
}



// Cinema.cs (Ticket Operations)

public partial class Cinema
{
   private Ticket[] tickets = new Ticket[20];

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

   public Ticket[] GetTickets()
   {
       return tickets;
   }

   public void Open()
   {
       Console.WriteLine("=== Cinema Opened ===");
       Console.WriteLine(" Projector ON");
   }

   public void Close()
   {
       Console.WriteLine(" Projector OFF");
       Console.WriteLine("=== Cinema Closed ===");
   }
}



// Cinema.Reporting.cs

public partial class Cinema
{
   public void PrintAll()
   {
       Console.WriteLine("\n --- All Tickets (from Cinema.Reporting) ---");

       foreach (var t in tickets)
       {
           if (t != null)
               t.Print();
       }
   }
}



// Extension Methods

static class TicketExtensions
{
   public static string Receipt(this Ticket t)
   {
       return
$@"========== RECEIPT ==========
Movie    : {t.MovieName}
Type     : {t.GetType().Name}
Price    : {t.Price}
Final    : {t.CalculateFinalPrice()}
Status   : {(t.IsBooked ? "Booked" : "Not Booked")}
=============================";
   }

   public static decimal TotalRevenue(this Ticket[] tickets)
   {
       decimal total = 0;

       foreach (var t in tickets)
       {
           if (t != null)
               total += t.CalculateFinalPrice();
       }

       return total;
   }
}



// Main Program

class Program
{
   static void Main()
   {
       Cinema cinema = new Cinema();

       cinema.Open();

       // Ticket t = new Ticket("Test",100);
       // ERROR: Cannot create instance of abstract class

       Ticket t1 = new StandardTicket("Inception", 80, "A5");
       Ticket t2 = new VIPTicket("Avengers", 200, true);
       Ticket t3 = new IMAXTicket("Dune", 130, true);

       t1.Book();
       t2.Book();
       t3.Book();

       cinema.AddTicket(t1);
       cinema.AddTicket(t2);
       cinema.AddTicket(t3);

       cinema.PrintAll();

       Console.WriteLine("\n --- Polymorphism: Final Price per Ticket ---");

       Ticket[] arr = { t1, t2, t3 };

       foreach (var t in arr)
       {
           Console.WriteLine($"{t.GetType().Name} => Final Price: {t.CalculateFinalPrice()}");
       }

       Console.WriteLine("\n --- Extension Method: Receipt ---");

       Console.WriteLine(t2.Receipt());

       Console.WriteLine("\n --- Extension Method: Total Revenue ---");

       Console.WriteLine($"Total Revenue: {arr.TotalRevenue()}");

       cinema.Close();
   }
}
       */
        }
    }
}
