namespace AssignmentSolutions;

public static class Assignment02CastingAndNullability
{
    public static void Run()
    {
        Console.WriteLine("\n[Assignment 02] Casting, Parsing, Nullability");

        #region Q1
        double d = 9.99;
        int x = (int)d;
        Console.WriteLine($"Q1: {(int)d} (fractional part is truncated during explicit cast)");
        #endregion

        #region Q2
        int n = 5;
        double d2 = n / 2.0;
        Console.WriteLine($"Q2: {d2} (smallest fix: use 2.0 to force floating-point division)");
        #endregion

        #region Q3
        Console.WriteLine("Q3: int age = int.Parse(Console.ReadLine() ?? \"0\");");
        #endregion

        #region Q4
        string s = "12a";
        try
        {
            int parsed = int.Parse(s);
            Console.WriteLine($"Q4: {parsed}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Q4: FormatException because '12a' is not a valid integer.");
        }
        #endregion

        #region Q5
        string input = "12a";
        Console.WriteLine(int.TryParse(input, out int number)
            ? $"Q5: {number}"
            : "Q5: Invalid");
        #endregion

        #region Q6
        object o1 = 10;
        int a = (int)o1;
        Console.WriteLine($"Q6: {a + 1} (unbox int then add 1)");
        #endregion

        #region Q7
        object o2 = 10;
        try
        {
            long lx = (long)o2;
            Console.WriteLine($"Q7: {lx}");
        }
        catch (InvalidCastException)
        {
            Console.WriteLine("Q7: InvalidCastException (boxed int cannot be directly unboxed as long).");
        }
        #endregion

        #region Q8
        object o3 = 10;
        long safe = o3 is int i ? i : o3 is long l ? l : -1;
        Console.WriteLine($"Q8: {safe}");
        #endregion

        #region Q9
        string? name = null;
        Console.WriteLine($"Q9: {name?.Length}");
        #endregion

        #region Q10
        string? name2 = null;
        int length = name2?.Length ?? 0;
        Console.WriteLine($"Q10: {length}");
        #endregion

        #region Q11
        string? maybeNull = null;
        bool ok = int.TryParse(maybeNull, out int safeInt);
        Console.WriteLine($"Q11: safe parse => success={ok}, value={safeInt}");
        #endregion

        #region Q12
        string? s2 = null;
        try
        {
            Console.WriteLine($"Q12: {s2!.Length}");
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("Q12: NullReferenceException. The null-forgiving operator (!) suppresses warning only.");
        }
        #endregion

        #region Q13
        string? s3 = null;
        int x13 = Convert.ToInt32(s3);
        Console.WriteLine($"Q13: {x13} (Convert.ToInt32(null) returns 0)");
        #endregion

        #region Q14
        string? s4 = null;
        try
        {
            _ = int.Parse(s4!);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Q14-A: int.Parse(null) throws {ex.GetType().Name}");
        }

        int b = Convert.ToInt32(s4);
        Console.WriteLine($"Q14-B: Convert.ToInt32(null) => {b}");
        #endregion

        #region Q15
        string? user = null;
        Console.WriteLine($"Q15: {(user is null ? "Guest" : user.ToUpper())}");
        #endregion
    }
}
