using System;
using System.Threading.Tasks;
using System.Diagnostics;

public class Exercise5
{
    public static async Task Run5()
    {
        Stopwatch stopwatch = new Stopwatch();

        Console.WriteLine("Ketma ket tayyorlash:");

        stopwatch.Start();

        await PrepareTeaAsync();

        await PrepareEggsAsync();

        stopwatch.Stop();

        Console.WriteLine("Nonushta tayyor");

        Console.WriteLine("Vaqt: " + stopwatch.ElapsedMilliseconds + " ms");

        Console.WriteLine();

        Console.WriteLine("Birgalikda tayyorlash:");

        stopwatch.Reset();

        stopwatch.Start();

        Task teaTask = PrepareTeaAsync();

        Task eggsTask = PrepareEggsAsync();

        await Task.WhenAll(teaTask, eggsTask);

        stopwatch.Stop();

        Console.WriteLine("Nonushta tayyor");

        Console.WriteLine("Vaqt: " + stopwatch.ElapsedMilliseconds + " ms");
    }

    static async Task PrepareTeaAsync()
    {
        Console.WriteLine("Choy tayyorlanmoqda");

        await Task.Delay(2000);

        Console.WriteLine("Choy tayyor");
    }

    static async Task PrepareEggsAsync()
    {
        Console.WriteLine("Tuxum tayyorlanmoqda");

        await Task.Delay(3000);

        Console.WriteLine("Tuxum tayyor");
    }
}