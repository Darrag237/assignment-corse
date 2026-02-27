using System.Diagnostics;
using System.Text;

namespace AssignmentSolutions;

public static class Assignment05ControlFlowLoopsArrays
{
    public static void Run()
    {
        Console.WriteLine("\n[Assignment 05] Control Flow, Loops, Arrays");

        Question01StringBuilderPerformance();
        Question02TicketPricingDemo();
        Question03SwitchAndSwitchExpression();
        Question04TernaryOperator();
        Question05PasswordValidationDemo();
        Question06ArrayProcessing();
    }

    private static void Question01StringBuilderPerformance()
    {
        var swConcat = Stopwatch.StartNew();
        string productList = string.Empty;
        for (int i = 1; i <= 5000; i++)
        {
            productList += "PROD-" + i + ",";
        }
        swConcat.Stop();

        var swBuilder = Stopwatch.StartNew();
        var builder = new StringBuilder();
        for (int i = 1; i <= 5000; i++)
        {
            builder.Append("PROD-").Append(i).Append(',');
        }
        string productList2 = builder.ToString();
        swBuilder.Stop();

        Console.WriteLine("Q1:");
        Console.WriteLine("- String concatenation is inefficient because each + creates a new string object in memory.");
        Console.WriteLine($"- Concat time: {swConcat.ElapsedMilliseconds} ms");
        Console.WriteLine($"- StringBuilder time: {swBuilder.ElapsedMilliseconds} ms");
        Console.WriteLine($"- Same prefix check: {productList.StartsWith("PROD-1") && productList2.StartsWith("PROD-1")}");
    }

    private static void Question02TicketPricingDemo()
    {
        int age = 20;
        int dayOfWeek = 6;
        bool hasStudentId = true;

        double basePrice;
        if (age < 5)
            basePrice = 0;
        else if (age <= 12)
            basePrice = 30;
        else if (age <= 59)
            basePrice = 50;
        else
            basePrice = 25;

        double weekendSurcharge = (dayOfWeek is 6 or 7) && basePrice > 0 ? 10 : 0;
        double subtotal = basePrice + weekendSurcharge;
        double studentDiscount = hasStudentId && subtotal > 0 ? subtotal * 0.20 : 0;
        double finalPrice = subtotal - studentDiscount;

        Console.WriteLine("Q2:");
        Console.WriteLine($"- Base price: {basePrice} LE");
        Console.WriteLine($"- Weekend surcharge: {weekendSurcharge} LE");
        Console.WriteLine($"- Student discount: -{studentDiscount:F2} LE");
        Console.WriteLine($"- Final price: {finalPrice:F2} LE");
    }

    private static void Question03SwitchAndSwitchExpression()
    {
        string fileExtension = ".pdf";

        string fileTypeSwitch;
        switch (fileExtension)
        {
            case ".pdf":
                fileTypeSwitch = "PDF Document";
                break;
            case ".docx":
            case ".doc":
                fileTypeSwitch = "Word Document";
                break;
            case ".xlsx":
            case ".xls":
                fileTypeSwitch = "Excel Spreadsheet";
                break;
            case ".jpg":
            case ".png":
            case ".gif":
                fileTypeSwitch = "Image File";
                break;
            default:
                fileTypeSwitch = "Unknown File Type";
                break;
        }

        string fileTypeExpr = fileExtension switch
        {
            ".pdf" => "PDF Document",
            ".docx" or ".doc" => "Word Document",
            ".xlsx" or ".xls" => "Excel Spreadsheet",
            ".jpg" or ".png" or ".gif" => "Image File",
            _ => "Unknown File Type"
        };

        Console.WriteLine($"Q3: switch={fileTypeSwitch}, switch expression={fileTypeExpr}");
    }

    private static void Question04TernaryOperator()
    {
        int temperature = 35;
        string weatherAdvice = temperature < 0
            ? "Freezing! Stay indoors."
            : temperature < 15
                ? "Cold. Wear a jacket."
                : temperature < 25
                    ? "Pleasant weather."
                    : temperature < 35
                        ? "Warm. Stay hydrated."
                        : "Hot! Avoid sun exposure.";

        Console.WriteLine($"Q4: {weatherAdvice}");
        Console.WriteLine("- Readability note: nested ternary is fine for short logic; if/else is clearer for long branches.");
    }

    private static void Question05PasswordValidationDemo()
    {
        string[] simulatedInputs = ["abc", "abc 1234", "abc12345", "Abcdefgh", "Abcd1234"];
        int attempts = 0;
        bool accepted = false;

        do
        {
            string password = simulatedInputs[attempts];
            attempts++;

            ValidatePassword(password, out bool hasMinLength, out bool hasUppercase, out bool hasDigit, out bool hasNoSpaces);

            if (hasMinLength && hasUppercase && hasDigit && hasNoSpaces)
            {
                Console.WriteLine($"Q5 Attempt {attempts}: Password accepted!");
                accepted = true;
                break;
            }

            Console.WriteLine($"Q5 Attempt {attempts}: Invalid password");
            if (!hasMinLength) Console.WriteLine("  - Minimum 8 characters required.");
            if (!hasUppercase) Console.WriteLine("  - At least one uppercase letter required.");
            if (!hasDigit) Console.WriteLine("  - At least one digit required.");
            if (!hasNoSpaces) Console.WriteLine("  - Spaces are not allowed.");

        } while (attempts < 5);

        if (!accepted)
        {
            Console.WriteLine("Q5: Account locked");
        }
    }

    private static void ValidatePassword(string password, out bool hasMinLength, out bool hasUppercase, out bool hasDigit, out bool hasNoSpaces)
    {
        hasMinLength = password.Length >= 8;
        hasUppercase = false;
        hasDigit = false;
        hasNoSpaces = true;

        foreach (char ch in password)
        {
            if (char.IsUpper(ch)) hasUppercase = true;
            if (char.IsDigit(ch)) hasDigit = true;
            if (char.IsWhiteSpace(ch)) hasNoSpaces = false;
        }
    }

    private static void Question06ArrayProcessing()
    {
        int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };

        Console.Write("Q6-a failing scores (<50): ");
        bool first = true;
        foreach (int score in scores)
        {
            if (score < 50)
            {
                Console.Write(first ? score : $", {score}");
                first = false;
            }
        }
        Console.WriteLine();

        int firstAbove90 = -1;
        foreach (int score in scores)
        {
            if (score > 90)
            {
                firstAbove90 = score;
                break;
            }
        }
        Console.WriteLine($"Q6-b first score above 90: {firstAbove90}");

        int sum = 0;
        int count = 0;
        foreach (int score in scores)
        {
            if (score >= 40)
            {
                sum += score;
                count++;
            }
        }
        double avg = count > 0 ? (double)sum / count : 0;
        Console.WriteLine($"Q6-c class average excluding <40: {avg:F2}");

        int gradeA = 0, gradeB = 0, gradeC = 0, gradeD = 0, gradeF = 0;
        foreach (int score in scores)
        {
            if (score >= 90) gradeA++;
            else if (score >= 80) gradeB++;
            else if (score >= 70) gradeC++;
            else if (score >= 60) gradeD++;
            else gradeF++;
        }

        Console.WriteLine($"Q6-d Grade counts => A:{gradeA}, B:{gradeB}, C:{gradeC}, D:{gradeD}, F:{gradeF}");
    }
}
