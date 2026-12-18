// Tcp Client
using System.Net;
using System.Net.Sockets;
using System.Text;

int port = 7000;

using TcpClient client = new();
await client.ConnectAsync(IPAddress.Loopback, port);

if (client.Connected)
    Console.WriteLine($"We a Connected to Server {client.Client.RemoteEndPoint}");
else
    Console.WriteLine("We a not Connected");

byte[] responseBuffer = new byte[1024];

NetworkStream stream = client.GetStream();

int bytes = await stream.ReadAsync(responseBuffer);

string responseMessage = Encoding.UTF8.GetString(responseBuffer);
Console.WriteLine($"Message From Server: {responseMessage} ({bytes})");

string requestMessage = "Hello My Diear Server From Client!";
byte[] requestBuffer = Encoding.UTF8.GetBytes(requestMessage);

await stream.WriteAsync(requestBuffer);
Console.WriteLine("Client Sended Message To Server");
