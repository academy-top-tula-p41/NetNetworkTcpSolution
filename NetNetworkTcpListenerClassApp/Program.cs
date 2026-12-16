// Tcp Listener

using System.Net;
using System.Net.Sockets;


int port = 7000;
//string localhostString = "127.0.0.1";
//IPAddress localhostAddress = IPAddress.Parse(localhostString);

TcpListener server = new TcpListener(IPAddress.Loopback, port);

try
{
    server.Start();
    Console.WriteLine("Server started...");

    while(true)
    {
        using TcpClient client = await server.AcceptTcpClientAsync();
        Console.WriteLine($"Accepted Client {client.Client.RemoteEndPoint}");
    }

}
catch(Exception ex)
{
    Console.WriteLine(ex.Message);
}
finally
{
    server.Stop();
}