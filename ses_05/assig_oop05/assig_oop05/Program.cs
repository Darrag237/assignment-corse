namespace assig_oop05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
          Q01 :

          // An Interface in C# is a contract that defines a set of methods or properties
          // that a class must implement. Interfaces contain only method signatures,
          // not the implementation.

          // Why we use interfaces instead of concrete classes:

          // 1. Loose Coupling
          // Classes depend on abstractions instead of specific implementations.

          // 2. Flexibility and Extensibility
          // Different classes can implement the same interface in different ways.

          // 3. Polymorphism
          // Code can work with different object types through the same interface.

          // Example

          interface IPrinter
          {
              void Print();
          }

          class TicketPrinter : IPrinter
          {
              public void Print()
              {
                  Console.WriteLine("Printing Ticket...");
              }
          }

          ----------

          Q02 :

          // a)
          // The problem is that both interfaces define a method named Greet().
          // The Translator class currently implements only one version of Greet(),
          // so both interfaces will use the same implementation.

          // b)
          // To fix this we use Explicit Interface Implementation.

          interface IEnglishSpeaker
          {
              void Greet();
          }

          interface IArabicSpeaker
          {
              void Greet();
          }

          class Translator : IEnglishSpeaker, IArabicSpeaker
          {
              void IEnglishSpeaker.Greet()
              {
                  Console.WriteLine("Hello");
              }

              void IArabicSpeaker.Greet()
              {
                  Console.WriteLine("Ahlan");
              }
          }

          // This technique is called Explicit Interface Implementation.


          // c)
          // No, you cannot call translator.Greet() directly anymore
          // because the methods are implemented explicitly.

          // They must be called through the interface reference.

          Translator t = new Translator();

          ((IEnglishSpeaker)t).Greet();
          ((IArabicSpeaker)t).Greet();

          ----------

          Q03 :

          // Shallow Copy:
          // Copies the object but keeps references to the same nested objects.

          // Deep Copy:
          // Copies the object and also creates new copies of all referenced objects.

          // When to use:

          // Shallow Copy:
          // When the object only contains value types or shared references are acceptable.

          // Deep Copy:
          // When you need a completely independent object.

          // Risk of Shallow Copy with reference fields:
          // Both objects will reference the same internal objects,
          // so modifying one affects the other.

          ----------

          Q04 :

          // Code Analysis

          class Department { public string Name; }

          class Employee
          {
              public string Title;
              public Department Dept;

              public Employee ShallowCopy() => (Employee)this.MemberwiseClone();
          }

          var e1 = new Employee { Title = "Dev", Dept = new Department { Name = "IT" } };
          var e2 = e1.ShallowCopy();

          e2.Title = "QA";
          e2.Dept.Name = "Testing";

          Console.WriteLine($"{e1.Title} - {e1.Dept.Name}");
          Console.WriteLine($"{e2.Title} - {e2.Dept.Name}");


          // Output:

          // Dev - Testing
          // QA - Testing

          // Explanation:
          // Title is copied as a separate value.
          // Dept is a reference type, so both objects share the same Department instance.
          // Changing Dept.Name through e2 affects e1 as well.

          ----------

          Part 02 :

          // Interface for printable objects

          interface IPrintable
          {
              void Print();
          }


          // Interface for booking operations

          interface IBookable
          {
              bool Book();
              bool Cancel();
              bool IsBooked { get; }
          }


          // Base Ticket class

          abstract class Ticket : IPrintable, IBookable, ICloneable
          {
              private static int counter = 0;

              public int TicketId { get; }

              public string MovieName { get; set; }

              protected decimal price;

              public decimal Price => price;

              public decimal PriceAfterTax => price * 1.14m;

              public bool IsBooked { get; private set; }

              public Ticket(string movie, decimal price)
              {
                  counter++;
                  TicketId = counter;

                  MovieName = movie;
                  this.price = price;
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

              public abstract void Print();

              public abstract object Clone();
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

              public override void Print()
              {
                  Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {SeatNumber} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
              }

              public override object Clone()
              {
                  return new StandardTicket(MovieName, Price, SeatNumber);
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

              public override void Print()
              {
                  Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | VIP | Lounge: {(LoungeAccess ? "Yes" : "No")} | Fee: {Fee} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
              }

              public override object Clone()
              {
                  return new VIPTicket(MovieName, Price, LoungeAccess);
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

              public override void Print()
              {
                  Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | IMAX | 3D: {(Is3D ? "Yes" : "No")} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
              }

              public override object Clone()
              {
                  return new IMAXTicket(MovieName, Price, Is3D);
              }
          }


          // Cinema class

          class Cinema
          {
              private Ticket[] tickets = new Ticket[20];

              public void OpenCinema()
              {
                  Console.WriteLine("=== Cinema Opened ===");
              }

              public void CloseCinema()
              {
                  Console.WriteLine("=== Cinema Closed ===");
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
                  Console.WriteLine("\n--- All Tickets ---");

                  foreach (var t in tickets)
                  {
                      if (t != null)
                          t.Print();
                  }
              }

              public Ticket[] GetTickets()
              {
                  return tickets;
              }
          }


          // BookingHelper

          static class BookingHelper
          {
              public static void PrintAll(IPrintable[] items)
              {
                  Console.WriteLine("\n--- BookingHelper.PrintAll ---");

                  foreach (var item in items)
                  {
                      item.Print();
                  }
              }
          }


          // Main Program

          class Program
          {
              static void Main()
              {
                  Cinema cinema = new Cinema();

                  cinema.OpenCinema();

                  Ticket t1 = new StandardTicket("Inception", 80, "A5");
                  Ticket t2 = new VIPTicket("Avengers", 200, true);
                  Ticket t3 = new IMAXTicket("Dune", 130, true);

                  t1.Book();
                  t2.Book();
                  t3.Book();

                  cinema.AddTicket(t1);
                  cinema.AddTicket(t2);
                  cinema.AddTicket(t3);

                  cinema.PrintAllTickets();

                  Console.WriteLine("\n--- Clone Test ---");

                  VIPTicket clone = (VIPTicket)t2.Clone();
                  clone.MovieName = "Interstellar";

                  Console.Write("Original : ");
                  t2.Print();

                  Console.Write("Clone    : ");
                  clone.Print();

                  Console.WriteLine("\n--- After Cancellation ---");

                  t1.Cancel();
                  t1.Print();

                  IPrintable[] arr =
                  {
                      t1,
                      t2,
                      t3
                  };

                  BookingHelper.PrintAll(arr);

                  cinema.CloseCinema();
              }
          }
                  */
        }
    }
}
