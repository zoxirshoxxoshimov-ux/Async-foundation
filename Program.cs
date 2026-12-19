using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Exercise1.Run();
        await Exercise2.Run2();
        await Exercise3.Run3();
        await Exercise4.Run4();
        await Exercise5.Run5();
    }
}
