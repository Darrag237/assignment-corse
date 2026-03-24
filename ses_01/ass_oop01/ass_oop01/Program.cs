namespace ass_oop01
{
    internal class Program
    {
        static void Main(string[] args)
        {
        //Q01:
            // Class and struct behave differently in C# mainly because of memory allocation
            // and copying behavior.

            // Class:
            // - Reference Type
            // - Stored in Heap
            // - When assigned to another variable, the reference is copied (both point to same object)
            /*
        class PersonClass
        {
            public int Age;
        }

        // Struct:
        // - Value Type
        // - Stored in Stack
        // - When assigned to another variable, the value is copied

        struct PersonStruct
        {
            public int Age;
        }

        class Program
        {
            static void Main()
            {
                // Class example
                PersonClass p1 = new PersonClass();
                p1.Age = 20;

                PersonClass p2 = p1;
                p2.Age = 30;

                Console.WriteLine(p1.Age); // Output: 30 (same reference)

                // Struct example
                PersonStruct s1;
                s1.Age = 20;

                PersonStruct s2 = s1;
                s2.Age = 30;

                Console.WriteLine(s1.Age); // Output: 20 (copied value)
            }
        }

----------
Q02:
// Access modifiers control the visibility of class members.

// public:
// Accessible from anywhere in the program.

// private:
// Accessible only inside the same class.

class Student
        {
            public string Name;   // accessible everywhere
            private int Age;      // accessible only inside this class

            public void SetAge(int age)
            {
                Age = age;
            }

            public void Print()
            {
                Console.WriteLine("Name: " + Name);
                Console.WriteLine("Age: " + Age);
            }
        }

        class Program
        {
            static void Main()
            {
                Student s = new Student();

                s.Name = "Ali";   // allowed

                // s.Age = 20;    // not allowed because Age is private

                s.SetAge(20);
                s.Print();
            }
        }

----------
Q03:
// Steps to create and use a Class Library in Visual Studio:

// 1. Open Visual Studio
// 2. Click "Create a new project"
// 3. Choose "Class Library (.NET)"
// 4. Give the project a name (e.g., MyLibrary)
// 5. Add classes inside the library
// 6. Build the project
// 7. In another project, add a reference to the Class Library
// 8. Use the classes from the library

// Example class inside the library

public class MathHelper
        {
            public int Add(int a, int b)
            {
                return a + b;
            }
        }

        // Example usage in another project

        class Program
        {
            static void Main()
            {
                MathHelper m = new MathHelper();
                Console.WriteLine(m.Add(3, 4));
            }
        }

----------
Q04:
// A Class Library is a collection of reusable classes, methods, and components
// compiled into a DLL file that can be used by other applications.

// Why we use Class Libraries:
// 1. Code Reusability (write once and reuse in many projects)
// 2. Better Organization of code
// 3. Easier Maintenance
// 4. Sharing functionality between multiple applications
// 5. Reducing code duplication

// Example

public class Calculator
        {
            public int Multiply(int a, int b)
            {
                return a * b;
            }
        }
            */
    }
    }
}
