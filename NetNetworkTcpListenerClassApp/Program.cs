// Tcp Listener

using System.Net;
using System.Net.Sockets;
using System.Text;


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

        string responseMessage = "Hello from Tcp Listener!";
        byte[] responseBuffer = Encoding.UTF8.GetBytes(responseMessage);

        NetworkStream stream = client.GetStream();

        await stream.WriteAsync(responseBuffer);
        Console.WriteLine($"Server Sended Message To Client");

        List<byte> requestList = new();
        byte[] requestBuffer = new byte[8];
        int bytes = 0;

        do{
            bytes = await stream.ReadAsync(requestBuffer);
            requestList.AddRange(requestBuffer.Take(bytes));
        } while (bytes > 0);

        string requestMessage = Encoding.UTF8.GetString(requestList.ToArray());
        Console.WriteLine($"Client Sended Message: {requestMessage}");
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