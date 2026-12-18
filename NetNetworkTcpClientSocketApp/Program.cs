// Client
using System.Net;
using System.Net.Sockets;
using System.Text;

int port = 5000;

using Socket clientSocket = new(
        AddressFamily.InterNetwork, 
        SocketType.Stream, 
        ProtocolType.Tcp);

try
{
    await clientSocket.ConnectAsync(IPAddress.Loopback, port);
    Console.WriteLine($"We a connect to Server {clientSocket.RemoteEndPoint}");

    byte[] responseBuffer = new byte[1024];
    int responseBytes = await clientSocket.ReceiveAsync(responseBuffer);

    string responseMessage = Encoding.UTF8.GetString(responseBuffer);
    Console.WriteLine($"Client Reseived from Server Message: {responseMessage} ({responseBytes})");

    string requestMessage = "Hello My Diear Server From Client!";
    byte[] requestBuffer = Encoding.UTF8.GetBytes(requestMessage);
    await clientSocket.SendAsync(requestBuffer);
    Console.WriteLine("Client Sended Request To Server");
}
catch(Exception ex)
{
    Console.WriteLine(ex.Message);
}