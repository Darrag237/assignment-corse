namespace AssignmentSolutions;

public static class Assignment01Basics
{
    private static int classField = 100;

    public static void Run()
    {
        Console.WriteLine("\n[Assignment 01] Fundamentals");

        #region Q1 Regions
        Console.WriteLine("Q1: Regions organize code in the IDE and do not affect runtime behavior.");
        #endregion

        #region Q2 Explicit vs implicit declaration
        int explicitVar = 10;
        var implicitVar = 20;
        Console.WriteLine($"Q2: explicit={explicitVar}, implicit={implicitVar}");
        #endregion

        #region Q3 Constants
        const double Pi = 3.14159;
        Console.WriteLine($"Q3: Pi constant = {Pi}");
        #endregion

        #region Q4 Scope
        int localVar = 50;
        Console.WriteLine($"Q4: classField={classField}, localVar={localVar}");
        #endregion

        #region Q5 Block scope
        if (true)
        {
            int blockVar = 30;
            Console.WriteLine($"Q5: blockVar inside block = {blockVar}");
        }
        #endregion

        #region Q6 Variable lifetime
        Console.WriteLine("Q6: Local variables live during method execution; static fields live for app lifetime.");
        #endregion

        #region Q7 Garbage collector
        Console.WriteLine("Q7: GC reclaims memory for unreferenced managed objects automatically.");
        #endregion

        #region Q8 Shadowing
        Console.WriteLine("Q8: Shadowing is allowed across nested scopes but not duplicate names in same scope.");
        #endregion

        #region Q9 Naming rules
        Console.WriteLine("Q9: Names start with letter/_; cannot contain spaces; cannot be reserved keywords without @ prefix.");
        #endregion

        #region Q10 Naming conventions
        Console.WriteLine("Q10: PascalCase for types/methods, camelCase for local variables/parameters.");
        #endregion

        #region Q11 Error types
        Console.WriteLine("Q11: Syntax/compile-time, runtime exceptions, and logical errors.");
        #endregion

        #region Q12 Exception handling importance
        Console.WriteLine("Q12: Exception handling prevents crashes and supports graceful recovery.");
        #endregion

        #region Q13 try/catch/finally
        try
        {
            _ = 10 / int.Parse("0");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Q13: Caught DivideByZeroException.");
        }
        finally
        {
            Console.WriteLine("Q13: finally always executes.");
        }
        #endregion

        #region Q14 Common exceptions
        Console.WriteLine("Q14: NullReferenceException, DivideByZeroException, IndexOutOfRangeException, FormatException.");
        #endregion

        #region Q15 Multiple catch blocks
        Console.WriteLine("Q15: Catch specific exceptions before general Exception.");
        #endregion

        #region Q16 throw vs throw ex
        Console.WriteLine("Q16: throw preserves stack trace; throw ex resets it.");
        #endregion

        #region Q17 Stack vs Heap
        Console.WriteLine("Q17: Value-type locals are usually on stack; reference objects are on heap.");
        #endregion

        #region Q18 Value vs reference
        int a = 5;
        int b = a;
        b = 10;

        var p1 = new Point { X = 5 };
        var p2 = p1;
        p2.X = 10;

        Console.WriteLine($"Q18: value types => a={a}, b={b}; reference types => p1.X={p1.X}, p2.X={p2.X}");
        #endregion

        #region Q19 object base type
        object value = "hello";
        Console.WriteLine($"Q19: object is base type. Type={value.GetType().Name}, Text={value}");
        #endregion
    }

    private class Point
    {
        public int X { get; set; }
    }
}
