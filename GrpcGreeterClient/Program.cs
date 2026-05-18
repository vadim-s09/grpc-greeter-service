using System;
using System.Threading.Tasks;
using GreeterClientServices;

class Program
{
    static async Task Main(string[] args)
    {
        var client = new GreeterClientWrapper("https://localhost:5001");

        var message = await client.SayHelloAsync();

        Console.WriteLine("Server-Antwort: " + message);
        Console.ReadKey();
    }
}
