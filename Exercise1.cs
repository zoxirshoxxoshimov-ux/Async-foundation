using System;
using System.Threading;

public class Exercise1
{
    public static void Run()
    {
        Thread firstThread = new Thread(() =>
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("Birinchi thread: " + i);
            }
        });

        Thread secondThread = new Thread(() =>
        {
            for (int i = 6; i <= 10; i++)
            {
                Console.WriteLine("Ikkinchi thread: " + i);
            }
        });

        firstThread.Start();
        secondThread.Start();

        firstThread.Join();
        secondThread.Join();

        Console.WriteLine("Barcha ishlar tugadi");
    }
}