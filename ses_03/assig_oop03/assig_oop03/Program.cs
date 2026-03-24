namespace assig_oop03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
Q01 :

// Identify the relationship type in each scenario

// a) A University has Departments. If the university is closed, the departments no longer exist.
// Answer: Composition
// Because the departments cannot exist independently from the university.

// b) A Driver uses a Car. The driver does not own the car.
// Answer: Association
// The driver interacts with the car but neither controls the lifecycle of the other.

// c) A Dog is an Animal.
// Answer: Inheritance
// Dog derives from the base class Animal.

// d) A Team has Players. If the team is deleted, the players still exist.
// Answer: Aggregation
// Players can exist independently from the team.

// e) A method receives a Logger as a parameter and calls it inside the method only.
// Answer: Dependency
// The method temporarily depends on Logger to perform a task.

----------

Q02 :

// a)
// A protected field can be accessed by a child class even if the child is in a different assembly.
// However, it cannot be accessed through an object instance from outside the class hierarchy.

// Example explanation:
// Child classes can access protected members directly,
// but external classes cannot access them even if they have an object.

// b)

// Difference between protected internal and private protected

// protected internal:
// Accessible from:
// - Any class in the same assembly
// - Any derived class even in a different assembly

// private protected:
// Accessible only from:
// - Derived classes
// - Within the same assembly only

// So private protected is more restrictive.


// c)

// sealed keyword on a class:
// Prevents other classes from inheriting from it.

sealed class ExampleClass
{
}

// sealed keyword on a method:
// Prevents overriding the method in further derived classes.

class Base
{
public virtual void Show() { }
}

class Child : Base
{
public sealed override void Show() { }
}


// d)

// Yes, you can create an object from a sealed class using new.
// sealed only prevents inheritance, not object creation.

sealed class Logger
{
}

class Program
{
static void Main()
{
Logger log = new Logger(); // valid
}
}

----------

Part 02 :

// Projector class (used in composition)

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

private decimal price;

public decimal Price
{
get { return price; }
set
{
    if (value > 0)
        price = value;
}
}

public decimal PriceAfterTax
{
get { return Price * 1.14m; }
}

public Ticket(string movieName, decimal price)
{
counter++;
TicketId = counter;

MovieName = movieName;
Price = price;
}

public static int GetTotalTickets()
{
return counter;
}

public override string ToString()
{
return "Ticket #" + TicketId +
       " | " + MovieName +
       " | Price: " + Price +
       " EGP | After Tax: " + PriceAfterTax + " EGP";
}
}


// StandardTicket class

class StandardTicket : Ticket
{
public string SeatNumber { get; set; }

public StandardTicket(string movieName, decimal price, string seat)
: base(movieName, price)
{
SeatNumber = seat;
}

public override string ToString()
{
return base.ToString() + " | Seat: " + SeatNumber;
}
}


// VIPTicket class

class VIPTicket : Ticket
{
public bool LoungeAccess { get; set; }

public decimal ServiceFee = 50;

public VIPTicket(string movieName, decimal price, bool lounge)
: base(movieName, price)
{
LoungeAccess = lounge;
}

public override string ToString()
{
string lounge = LoungeAccess ? "Yes" : "No";

return base.ToString() +
       " | Lounge: " + lounge +
       " | Service Fee: " + ServiceFee + " EGP";
}
}


// IMAXTicket class

class IMAXTicket : Ticket
{
public bool Is3D { get; set; }

public IMAXTicket(string movieName, decimal price, bool is3D)
: base(movieName, price)
{
Is3D = is3D;

if (Is3D)
    Price += 30;
}

public override string ToString()
{
string val = Is3D ? "Yes" : "No";

return base.ToString() + " | IMAX 3D: " + val;
}
}


// Cinema class

class Cinema
{
public string CinemaName { get; set; }

private Projector projector = new Projector();

private Ticket[] tickets = new Ticket[20];

public Cinema(string name)
{
CinemaName = name;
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

foreach (var t in tickets)
{
    if (t != null)
        Console.WriteLine(t.ToString());
}

Console.WriteLine();
Console.WriteLine("========== Statistics ==========");
Console.WriteLine("Total Tickets Created: " + Ticket.GetTotalTickets());
}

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
}


// BookingHelper class

static class BookingHelper
{
private static int counter = 0;

public static string GenerateBookingReference()
{
counter++;
return "BK-" + counter;
}

public static decimal CalcGroupDiscount(int count, decimal price)
{
decimal total = count * price;

if (count >= 5)
    total *= 0.9m;

return total;
}
}


// Main program

class Program
{
static void Main()
{
Cinema cinema = new Cinema("Cairo Cinema");

cinema.OpenCinema();

Ticket t1 = new StandardTicket("Inception", 120, "A-5");
Ticket t2 = new VIPTicket("Avengers", 200, true);
Ticket t3 = new IMAXTicket("Dune", 180, false);

cinema.AddTicket(t1);
cinema.AddTicket(t2);
cinema.AddTicket(t3);

cinema.PrintAllTickets();

Console.WriteLine();
Console.WriteLine("Booking Ref 1: " + BookingHelper.GenerateBookingReference());
Console.WriteLine("Booking Ref 2: " + BookingHelper.GenerateBookingReference());

decimal discount = BookingHelper.CalcGroupDiscount(5, 100);

Console.WriteLine();
Console.WriteLine("Group Discount (5 x 100 EGP): " + discount + " EGP (10% off)");

cinema.CloseCinema();
}
}
*/
        }
    }
}
