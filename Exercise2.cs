using System;
using System.Threading.Tasks;

public class Exercise2
{
    public static async Task Run2()
    {
        await WaitForTeaAsync();

        Console.WriteLine("Choy ichamiz");
    }

    static async Task WaitForTeaAsync()
    {
        Console.WriteLine("Choy tayyorlanmoqda");

        await Task.Delay(2000);

        Console.WriteLine("Choy tayyor");
    }
}