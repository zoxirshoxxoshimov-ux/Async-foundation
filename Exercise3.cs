using System;
using System.Threading.Tasks;

public class Exercise3
{
    public static async Task Run3()
    {
        Console.Write("Son: ");

        string input = Console.ReadLine();

        int number;

        if (int.TryParse(input, out number) == false)
        {
            Console.WriteLine("Iltimos butun son kiriting.");
            return;
        }

        if (number < 1 || number > 100000)
        {
            Console.WriteLine("Son 1 dan 100000 gacha bolishi kerak.");
            return;
        }

        long result = await Task.Run(() => CalculateSum(number));

        Console.WriteLine("Yigindi: " + result);
    }

    static long CalculateSum(int number)
    {
        long sum = 0;

        for (int i = 1; i <= number; i++)
        {
            sum = sum + i;
        }

        return sum;
    }
}