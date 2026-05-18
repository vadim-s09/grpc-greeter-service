using Grpc.Core;
using Greeter;

namespace GreeterServer.Services
{
    public class GreeterService : Greeter.Greeter.GreeterBase
    {
        public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
        {
            // Benutzername aus dem Request übernehmen
            var username = string.IsNullOrWhiteSpace(request.Name) ? "Unbekannt" : request.Name;

            Console.WriteLine($"SayHello() wurde aufgerufen");
            Console.WriteLine($"Client gestartet von Benutzer: {username}");

            return Task.FromResult(new HelloReply
            {
                Message = $"Hallo, {username}!"
            });
        }
    }
}
