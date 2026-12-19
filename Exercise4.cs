using System;
using System.IO;
using System.Threading.Tasks;

public class Exercise4
{
    public static async Task Run4()
    {
        Directory.CreateDirectory("data");

        Console.Write("Matn: ");
        string text = Console.ReadLine();

        WriteText("data/message.txt", text);

        string syncResult = File.ReadAllText("data/message.txt");

        Console.WriteLine("Sinxron oqildi: " + syncResult);

        Console.WriteLine("Matn bir xil: " + (text == syncResult));

        await WriteTextAsync("data/message.txt", text);

        string asyncResult = await File.ReadAllTextAsync("data/message.txt");

        Console.WriteLine("Asinxron oqildi: " + asyncResult);

        Console.WriteLine("Matn bir xil: " + (text == asyncResult));
    }

    static void WriteText(string path, string text)
    {
        File.WriteAllText(path, text);
    }

    static async Task WriteTextAsync(string path, string text)
    {
        await File.WriteAllTextAsync(path, text);
    }
}