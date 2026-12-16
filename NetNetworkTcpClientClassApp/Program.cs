// Tcp Client
using System.Net;
using System.Net.Sockets;

int port = 7000;

using TcpClient client = new();
await client.ConnectAsync(IPAddress.Loopback, port);

if (client.Connected)
    Console.WriteLine($"We a Connected to Server {client.Client.RemoteEndPoint}");
else
    Console.WriteLine("We a not Connected");