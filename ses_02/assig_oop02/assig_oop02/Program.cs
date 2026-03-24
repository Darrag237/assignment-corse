namespace assig_oop02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             Q01 :

// a) Problems with this design (Encapsulation issues):
// 1. Owner and Balance are public fields, so any external code can modify them directly.
//    For example someone could set Balance = -1000.
// 2. Withdraw() has no validation, so it allows withdrawing more than the available balance.

// b) Fixing the class with proper encapsulation:
// - Make the fields private.
// - Use public properties with validation.
// - Prevent invalid balance values.
// - Add validation inside Withdraw() to ensure enough balance.

// c) Why exposing public fields is bad practice:
// - Breaks encapsulation.
// - Allows invalid or unsafe data modification.
// - Makes future changes difficult because external code depends on internal fields.
// - Removes control over how data is accessed or modified.

----------

Q02 :

// Difference between a field and a property in C#

// Field:
// - A variable that stores data directly inside a class.
// - Usually private.
// - Does not contain logic.

// Property:
// - A special member that provides controlled access to a field.
// - Uses get and set accessors.
// - Can contain validation or logic.

// Example:

class Product
{
   private double price; // field

   public double Price   // property
   {
       get { return price; }
       set
       {
           if (value > 0)
               price = value;
       }
   }

   // Read-only calculated property
   public double PriceWithTax
   {
       get { return price * 1.14; }
   }
}

----------

Q03 :

// a) this[int index] is called an Indexer.
// It allows objects of the class to be accessed like an array.

public class StudentRegister
{
   private string[] names = new string[5];

   public string this[int index]
   {
       get { return names[index]; }
       set { names[index] = value; }
   }
}

// Example usage:
// StudentRegister register = new StudentRegister();
// register[0] = "Ali";
// Console.WriteLine(register[0]);


// b) If someone writes:
register[10] = "Ali";

// This will cause an IndexOutOfRangeException
// because the array size is only 5.

// Safer indexer:

public string this[int index]
{
   get
   {
       if (index >= 0 && index < names.Length)
           return names[index];
       return null;
   }
   set
   {
       if (index >= 0 && index < names.Length)
           names[index] = value;
   }
}


// c) Yes, a class can have more than one indexer.
// For example accessing by string instead of int.

public string this[string name]
{
   get
   {
       foreach (var n in names)
       {
           if (n == name)
               return n;
       }
       return null;
   }
}

----------

Q04 :

// a) Meaning of static keyword:

// static means the member belongs to the class itself
// not to individual objects.

// TotalOrders:
// - Shared between all Order objects.
// - Stored once for the entire class.

// Item:
// - Instance field.
// - Each object has its own copy.

public class Order
{
   public static int TotalOrders = 0;
   public string Item;

   public Order(string item)
   {
       Item = item;
       TotalOrders++;
   }
}


// b) Can a static method access Item directly?

// No.

// Because static methods belong to the class,
// while Item belongs to a specific object instance.

// A static method must receive an object reference
// to access instance members.

----------

Part 02 :

// TicketType enum

enum TicketType
{
   Standard,
   VIP,
   IMAX
}

// SeatLocation struct

struct SeatLocation
{
   public char Row;
   public int Number;

   public SeatLocation(char row, int number)
   {
       Row = row;
       Number = number;
   }

   public override string ToString()
   {
       return Row + "-" + Number;
   }
}


// Ticket class

class Ticket
{
   private string movieName;
   private double price;

   public string MovieName
   {
       get { return movieName; }
       set
       {
           if (!string.IsNullOrEmpty(value))
               movieName = value;
       }
   }

   public TicketType Type { get; set; }

   public SeatLocation Seat { get; set; }

   public double Price
   {
       get { return price; }
       set
       {
           if (value > 0)
               price = value;
       }
   }

   public double PriceAfterTax
   {
       get { return price * 1.14; }
   }

   private static int ticketCounter = 0;

   public int TicketId { get; }

   public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
   {
       ticketCounter++;
       TicketId = ticketCounter;

       MovieName = movieName;
       Type = type;
       Seat = seat;
       Price = price;
   }

   public static int GetTotalTicketsSold()
   {
       return ticketCounter;
   }
}


// Cinema class

class Cinema
{
   private Ticket[] tickets = new Ticket[20];

   public Ticket this[int index]
   {
       get
       {
           if (index >= 0 && index < tickets.Length)
               return tickets[index];

           return null;
       }

       set
       {
           if (index >= 0 && index < tickets.Length)
               tickets[index] = value;
       }
   }

   public Ticket GetMovie(string movieName)
   {
       foreach (var t in tickets)
       {
           if (t != null && t.MovieName == movieName)
               return t;
       }

       return null;
   }

   public bool AddTicket(Ticket t)
   {
       for (int i = 0; i < tickets.Length; i++)
       {
           if (tickets[i] == null)
           {
               tickets[i] = t;
               return true;
           }
       }

       return false;
   }
}


// BookingHelper static class

static class BookingHelper
{
   private static int counter = 0;

   public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
   {
       double total = numberOfTickets * pricePerTicket;

       if (numberOfTickets >= 5)
           total *= 0.9;

       return total;
   }

   public static string GenerateBookingReference()
   {
       counter++;
       return "BK-" + counter;
   }
}


// Main Program

class Program
{
   static void Main()
   {
       Cinema cinema = new Cinema();

       for (int i = 0; i < 3; i++)
       {
           Console.WriteLine("Enter data for Ticket " + (i + 1));

           Console.Write("Movie Name: ");
           string name = Console.ReadLine();

           Console.Write("Ticket Type (0=Standard,1=VIP,2=IMAX): ");
           TicketType type = (TicketType)int.Parse(Console.ReadLine());

           Console.Write("Seat Row: ");
           char row = char.Parse(Console.ReadLine());

           Console.Write("Seat Number: ");
           int number = int.Parse(Console.ReadLine());

           Console.Write("Price: ");
           double price = double.Parse(Console.ReadLine());

           SeatLocation seat = new SeatLocation(row, number);

           Ticket ticket = new Ticket(name, type, seat, price);

           cinema.AddTicket(ticket);
       }

       Console.WriteLine("========== All Tickets ==========");

       for (int i = 0; i < 3; i++)
       {
           Ticket t = cinema[i];

           Console.WriteLine(
               "Ticket #" + t.TicketId + " | " +
               t.MovieName + " | " +
               t.Type + " | Seat: " +
               t.Seat + " | Price: " +
               t.Price + " | After Tax: " +
               t.PriceAfterTax);
       }

       Console.WriteLine("Enter movie name to search:");
       string search = Console.ReadLine();

       Ticket found = cinema.GetMovie(search);

       if (found != null)
       {
           Console.WriteLine(
               "Found: Ticket #" + found.TicketId + " | " +
               found.MovieName + " | " +
               found.Type + " | Seat: " +
               found.Seat + " | Price: " +
               found.Price);
       }
       else
       {
           Console.WriteLine("Movie not found");
       }

       Console.WriteLine("Total Tickets Sold: " + Ticket.GetTotalTicketsSold());

       Console.WriteLine("Booking Reference 1: " + BookingHelper.GenerateBookingReference());
       Console.WriteLine("Booking Reference 2: " + BookingHelper.GenerateBookingReference());

       double discount = BookingHelper.CalcGroupDiscount(5, 80);

       Console.WriteLine("Group Discount (5 tickets x 80 EGP): " + discount);
   }
}

             */
        }
    }
}
