namespace AssignmentSolutions;

public static class Assignment03EnumsArraysMethods
{
    private enum CourseDayOfWeek
    {
        Saturday = 1,
        Sunday,
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday
    }

    private enum Grade
    {
        A,
        B,
        C,
        D,
        F
    }

    public static void Run()
    {
        Console.WriteLine("\n[Assignment 03] Enums, Arrays, Functions");

        Part1Enums();
        Part2Arrays();
        Part3Functions();
        MiniStudentGradeManager();
    }

    private static void Part1Enums()
    {
        int dayNumber = 3;
        var day = (CourseDayOfWeek)dayNumber;

        Console.WriteLine($"Part1-Q1: day {dayNumber} => {day}");
        switch (day)
        {
            case CourseDayOfWeek.Friday:
            case CourseDayOfWeek.Saturday:
                Console.WriteLine("It's the Weekend");
                break;
            default:
                Console.WriteLine("It's a Workday");
                break;
        }
    }

    private static void Part2Arrays()
    {
        int[] numbers = [10, 25, 3, 47, 12];
        int sum = 0;
        int max = numbers[0];
        int min = numbers[0];

        for (int i = 0; i < numbers.Length; i++)
        {
            int value = numbers[i];
            sum += value;
            if (value > max) max = value;
            if (value < min) min = value;
        }

        double average = (double)sum / numbers.Length;
        Console.WriteLine($"Part2-Q1: Sum={sum}, Avg={average:F1}, Max={max}, Min={min}");

        Console.Write("Part2-Q1 Reverse: ");
        for (int i = numbers.Length - 1; i >= 0; i--)
        {
            Console.Write(i == 0 ? $"{numbers[i]}\n" : $"{numbers[i]}, ");
        }

        int[,] grades =
        {
            { 90, 85, 88, 92 },
            { 70, 75, 72, 78 },
            { 95, 89, 91, 94 }
        };

        double classTotal = 0;
        int classCount = 0;

        for (int student = 0; student < 3; student++)
        {
            int studentSum = 0;
            for (int subject = 0; subject < 4; subject++)
            {
                studentSum += grades[student, subject];
                classTotal += grades[student, subject];
                classCount++;
            }

            double studentAvg = (double)studentSum / 4;
            Console.WriteLine($"Part2-Q2: Student {student + 1} average = {studentAvg:F2}");
        }

        Console.WriteLine($"Part2-Q2: Class average = {classTotal / classCount:F2}");
    }

    private static void Part3Functions()
    {
        double n1 = 20;
        double n2 = 4;
        Console.WriteLine($"Part3-Q1 Add={Add(n1, n2)}, Sub={Subtract(n1, n2)}, Mul={Multiply(n1, n2)}, Div={Divide(n1, n2)}");

        CalculateCircle(5, out double area, out double circumference);
        Console.WriteLine($"Part3-Q2 radius=5 => area={area:F2}, circumference={circumference:F2}");
    }

    private static void MiniStudentGradeManager()
    {
        int[] scores = [95, 82, 67, 74, 55];
        Console.WriteLine("Mini Student Grade Manager:");

        for (int i = 0; i < scores.Length; i++)
        {
            Console.WriteLine($"Student {i + 1}: {scores[i]} -> Grade: {GetGrade(scores[i])}");
        }

        double average = CalculateAverage(scores);
        GetMinMax(scores, out int min, out int max);

        Console.WriteLine($"Average: {average:F1}");
        Console.WriteLine($"Highest Score: {max}");
        Console.WriteLine($"Lowest Score: {min}");
    }

    private static double Add(double a, double b) => a + b;
    private static double Subtract(double a, double b) => a - b;
    private static double Multiply(double a, double b) => a * b;

    private static double Divide(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Cannot divide by zero.");
            return double.NaN;
        }

        return a / b;
    }

    private static void CalculateCircle(double radius, out double area, out double circumference)
    {
        area = Math.PI * radius * radius;
        circumference = 2 * Math.PI * radius;
    }

    private static Grade GetGrade(int score) => score switch
    {
        >= 90 => Grade.A,
        >= 80 => Grade.B,
        >= 70 => Grade.C,
        >= 60 => Grade.D,
        _ => Grade.F
    };

    private static double CalculateAverage(int[] scores)
    {
        int total = 0;
        foreach (int score in scores)
        {
            total += score;
        }

        return (double)total / scores.Length;
    }

    private static void GetMinMax(int[] scores, out int min, out int max)
    {
        min = scores[0];
        max = scores[0];

        foreach (int score in scores)
        {
            if (score < min) min = score;
            if (score > max) max = score;
        }
    }
}
