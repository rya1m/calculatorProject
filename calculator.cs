using System;
using System.Data;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        Console.WriteLine("🔢 Scientific Calculator");
        Console.WriteLine("Type expressions like:");
        Console.WriteLine("2 + 3 * 4, sqrt(16), pow(2,3), sin(30), cos(60), log(100)");
        Console.WriteLine("Type 'exit' to quit.\n");

        while (true)
        {
            Console.Write(">> ");
            string input = Console.ReadLine()?.ToLower();

            if (input == "exit")
                break;

            try
            {
                double result = Evaluate(input);
                Console.WriteLine($"= {result}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}\n");
            }
        }
    }

    static double Evaluate(string input)
    {
        input = input.Replace(" ", "");

        // دعم الدوال
        input = input.Replace("sqrt", "Math.Sqrt")
                     .Replace("pow", "Math.Pow")
                     .Replace("log", "Math.Log")
                     .Replace("sin", "Math.Sin")
                     .Replace("cos", "Math.Cos");

        // تحويل الدوال الزاوية إلى راديان
        input = Regex.Replace(input, @"Math\.(Sin|Cos)\(([^)]+)\)", m =>
        {
            string fn = m.Groups[1].Value;
            string arg = m.Groups[2].Value;
            return $"Math.{fn}(Math.PI * ({arg}) / 180)";
        });

        // تقييم التعبير
        var table = new DataTable();
        var value = table.Compute(input, "");
        return Convert.ToDouble(value);
    }
}
