// Tcp Chat Client

using Spectre.Console;
using System.Net;
using System.Net.Sockets;

int port = 8000;
using TcpClient client = new();

string serverIp = IPAddress.Loopback.ToString();

string name = AnsiConsole.Ask<string>("Input your name:");
serverIp = AnsiConsole.Ask<string>($"Input Server's Ip Address ({serverIp})", serverIp);

StreamWriter? writer = null;
StreamReader? reader = null;

try
{
    await client.ConnectAsync(serverIp, port);
    AnsiConsole.MarkupLine($"[magenta]We a connected to Server[/]");

    writer = new(client.GetStream());
    reader = new(client.GetStream());

    if (writer is null || reader is null)
        return;

    Task.Run(() => ReadMessageAsync(reader));
    await WriteMessageAsync(writer);
    
}
catch(Exception ex)
{
    AnsiConsole.MarkupLine($"[red]<error>: [/] {ex.Message}");
}

writer?.Close();
reader?.Close();


async Task WriteMessageAsync(StreamWriter writer)
{
    await writer.WriteLineAsync(name);
    await writer.FlushAsync();

    AnsiConsole.MarkupLine("Input message and press <Enter> for sending");

    while(true)
    {
        string? message = AnsiConsole.Ask<string>("[darkorange]Message: [/]");

        await writer.WriteLineAsync(name);
        await writer.FlushAsync();
    }
}

async Task ReadMessageAsync(StreamReader reader)
{
    while(true)
    {
        try
        {
            string? message = await reader.ReadLineAsync();
            if (String.IsNullOrEmpty(message))
                continue;
            PrintMessage(message);
        }
        catch(Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]<error>: [/]{ex.Message}");
        }
    }
}

void PrintMessage(string message)
{

}