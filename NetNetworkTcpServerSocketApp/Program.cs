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
serverSocket.Listen();
Console.WriteLine("Server started...");

while(true)
{
    Socket clientSocket = await serverSocket.AcceptAsync();
    Console.WriteLine($"Accept Client Socket: {clientSocket.RemoteEndPoint}");

    string responseMessage = "Hello from Server!";
    byte[] responseBuffer = Encoding.UTF8.GetBytes(responseMessage);
    int responseBytes = await clientSocket.SendAsync(responseBuffer);
    Console.WriteLine($"Server Sended to Client Message: {responseMessage} ({responseBytes})");

    List<byte> requestList = new();
    byte[] requestBuffer = new byte[8];
    int bytes = 0;

    do
    {
        bytes = await clientSocket.ReceiveAsync(requestBuffer);
        requestList.AddRange(requestBuffer.Take(bytes));
    } while(bytes >  0);

    string requestMessage = Encoding.UTF8.GetString(requestList.ToArray());
    Console.WriteLine($"Client Sended Message: {requestMessage}");
}

