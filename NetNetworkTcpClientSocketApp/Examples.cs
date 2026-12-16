using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace NetNetworkTcpClientSocketApp
{
    static class Examples
    {
        public static async Task SocketClientToWebServer()
        {
            int port = 80;
            string url = "www.google.com";

            using Socket clientSocket = new Socket(
                AddressFamily.InterNetwork,
                SocketType.Stream,
                ProtocolType.Tcp);

            try
            {
                await clientSocket.ConnectAsync(url, port);
                Console.WriteLine($"We are connected to {url}");

                // Connection Info
                Console.WriteLine($"Address of server: {clientSocket.RemoteEndPoint}");
                Console.WriteLine($"Address of local: {clientSocket.LocalEndPoint}");

                // Send to Server
                string message = $"GETH / HTTP/1.1\r\nHost: {url}\r\nConnection: close\r\n\r\n";
                byte[] messageBuffer = Encoding.UTF8.GetBytes(message);

                int sendedBytes = await clientSocket.SendAsync(messageBuffer);
                Console.WriteLine($"We a sended to server {sendedBytes} bytes");

                // Receive from Server
                byte[] responsePartBuffer = new byte[1024];
                StringBuilder response = new();
                int responsePartBytes;

                do
                {
                    responsePartBytes = await clientSocket.ReceiveAsync(responsePartBuffer);
                    string responsePart = Encoding.UTF8.GetString(responsePartBuffer);
                    response.Append(responsePart);

                } while (responsePartBytes > 0);

                Console.WriteLine($"Server Response: {response}");





                await clientSocket.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
