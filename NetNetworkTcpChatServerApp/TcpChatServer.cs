using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Net.Sockets;
using Spectre.Console;

namespace NetNetworkTcpChatServerApp
{
    public class TcpChatServer
    {
        int port = 8000;
        TcpListener listener;
        List<TcpChatClient> clients;

        public TcpChatServer()
        {
            string hostName = Dns.GetHostName();
            IPHostEntry hostEntry = Dns.GetHostEntry(hostName);

            IPAddress? hostAddressIp4
                = hostEntry.AddressList
                           .FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);

            if (hostAddressIp4 is null)
                throw new Exception("No IPv4 address found for this host");

            listener = new(hostAddressIp4, port);
            clients = new();
        }
        public async Task ListenAsync()
        {
            try
            {
                listener.Start();
                Panel serverStartInfoPanel 
                    = new Panel($"Server End Point: [red]{listener.LocalEndpoint}[/]")
                      .Header("Server Start Info");
                AnsiConsole.Write(serverStartInfoPanel);

                while(true)
                {
                    TcpClient client = await listener.AcceptTcpClientAsync();

                    Panel clientInfoPanel
                    = new Panel($"Client Accept End Point: [cyan]{client.Client.RemoteEndPoint}[/]")
                      .Header("Client Info");
                    AnsiConsole.Write(clientInfoPanel);

                    TcpChatClient chatClient = new(this, client);
                    clients.Add(chatClient);

                    Task.Run(chatClient.ProcessAsync);
                }
            }
            catch(Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]<error>: [/]{ex.Message}");
            }
            finally
            {
                // DidconnectAll()
            }
        }
        public async Task BroadcastMessageAsync(string message, string id)
        {
            foreach(var client in clients)
            {
                if(client.Id != id)
                {
                    await client.Writer.WriteLineAsync(message);
                    await client.Writer.FlushAsync();
                }
            }
        }
        public void RemoveConnect(string id)
        {
            var client = clients.FirstOrDefault(c => c.Id == id);
            
            if(client is not null)
                clients.Remove(client);

            client?.Close();
        }
        public void DidconnectAll()
        {
            foreach(var client in clients)
                client.Close();
            listener.Stop();
        }
    }
}

