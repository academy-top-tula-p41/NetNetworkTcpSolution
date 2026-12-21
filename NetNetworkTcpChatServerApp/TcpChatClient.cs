using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace NetNetworkTcpChatServerApp
{
    public class TcpChatClient
    {
        public string Id { get; } = Guid.NewGuid().ToString();
        public StreamWriter Writer { get; }
        public StreamReader Reader { get; }

        TcpChatServer server;
        TcpClient client;

        public TcpChatClient(TcpChatServer server, TcpClient client)
        {
            this.server = server;
            this.client = client;
            NetworkStream stream = client.GetStream();
            Writer = new StreamWriter(stream);
            Reader = new StreamReader(stream);
        }

        public async Task ProcessAsync()
        {
            try
            {
                string? clientName = await Reader.ReadLineAsync();
                string? message = $"[magenta]<{clientName}>[/] joined the chat.";

                await server.BroadcastMessageAsync(message, Id);
                AnsiConsole.MarkupLine($"[blue]<{clientName}>[/] joined the chat.");

                while (true)
                {
                    try
                    {
                        message = await Reader.ReadLineAsync();
                        if (message is null)
                            continue;
                        message = $"[green]<{clientName}>[/]: {message}";

                        await server.BroadcastMessageAsync(message, Id);
                        AnsiConsole.MarkupLine(message);

                    }
                    catch (Exception ex)
                    {
                        message = $"[red]<{clientName}>[/] left the chat";

                        await server.BroadcastMessageAsync(message, Id);
                        AnsiConsole.MarkupLine(message);
                        break;
                    }
                }
            }
            catch(Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]<error>: [/] {ex.Message}");
            }
            finally
            {
                server.RemoveConnect(Id);
            }
        }

        public void Close()
        {
            Writer.Close();
            Reader.Close();
            client.Close();
        }
    }
}
