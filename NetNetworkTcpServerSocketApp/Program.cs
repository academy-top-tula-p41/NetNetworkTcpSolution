// Server
using System.Net;
using System.Net.Sockets;
using System.Text;

int port = 5000;
IPEndPoint serverEndPoint = new(IPAddress.Loopback, port);
using Socket serverSocket = new(
    AddressFamily.InterNetwork,
    SocketType.Stream,
    ProtocolType.Tcp);

serverSocket.Bind(serverEndPoint);
serverSocket.Listen(1000);
Console.WriteLine("Server started...");

while(true)
{
    Socket clientSocket = await serverSocket.AcceptAsync();
    Console.WriteLine($"Accept Client Socket: {clientSocket.RemoteEndPoint}");

    string responseMessage = "Hello from Server!";
    byte[] responseBuffer = Encoding.UTF8.GetBytes(responseMessage);
    int responseBytes = await clientSocket.SendAsync(responseBuffer);
    Console.WriteLine($"Server Sended to Client Message: {responseMessage} ({responseBytes})");
}

