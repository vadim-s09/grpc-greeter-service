using System;
using System.Net.Http;
using System.Threading.Tasks;
using Grpc.Net.Client;
using Grpc.Core;
using System.Security.Principal;

namespace GreeterClientServices
{
    public class GreeterClientWrapper
    {
        private readonly Greeter.Greeter.GreeterClient _client;

        public GreeterClientWrapper(string serverAddress)
        {
            // Handler für HTTPS und Windows-Namen
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };

            var channel = GrpcChannel.ForAddress(serverAddress, new GrpcChannelOptions
            {
                HttpHandler = handler
            });

            _client = new Greeter.Greeter.GreeterClient(channel);
        }

        public async Task<string> SayHelloAsync()
        {
            // Windows-Benutzername lokal holen
            var username = Environment.UserName;

            var request = new Greeter.HelloRequest { Name = username };
            var reply = await _client.SayHelloAsync(request);

            return reply.Message;
        }
    }
}
