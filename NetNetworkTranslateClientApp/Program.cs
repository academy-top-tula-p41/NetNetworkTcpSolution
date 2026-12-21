// Translate Client

using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using NetNetworkTranslateClientApp;
using Spectre.Console;

int port = 8000;
using TcpClient client = new();

Panel clientInfoPanel =
    new Panel($"End Point: [cyan]{client.Client.LocalEndPoint}[/]")
    .Header("Client Info");


await client.ConnectAsync(IPAddress.Loopback, port);

//Panel serverInfoPanel =
//    new Panel($"End Point: {client.Client.RemoteEndPoint}")
//    .Header("Server Info");


NetworkStream stream = client.GetStream();
using StreamReader reader = new StreamReader(stream);
using StreamWriter writer = new StreamWriter(stream);

while(true)
{
    AnsiConsole.Clear();
    AnsiConsole.Write(clientInfoPanel);
    //AnsiConsole.Write(serverInfoPanel);

    var select = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("Select Action")
            .AddChoices("Translate Word", "Add New Word", "Exit"));
    
    Message? message = null;

    switch (select)
    {
        case "Translate Word":
            var word = AnsiConsole.Ask<string>("Input word for translate:");
            message = new()
            {
                Text = word,
            };
            var request = JsonSerializer.Serialize(message);
            await writer.WriteLineAsync(request);
            await writer.FlushAsync();

            string? response = await reader.ReadLineAsync();
            message = JsonSerializer.Deserialize<Message>(response);

            AnsiConsole.MarkupLine($"[green]{word}[/]: [cyan]{message.Text}[/]");
            Console.ReadKey();

            break;
        case "Add New Word":
            var wordNew = AnsiConsole.Ask<string>("Input english word:");
            var translateNew = AnsiConsole.Ask<string>("Input russian translate:");

            message = new()
            {
                Code = MessageCode.Add,
                Text = wordNew.Trim() + ":" + translateNew.Trim()
            };

            request = JsonSerializer.Serialize(message);
            await writer.WriteLineAsync(request);
            await writer.FlushAsync();

            response = await reader.ReadLineAsync();
            message = JsonSerializer.Deserialize<Message>(response);

            if(message.Code == MessageCode.Add)
                AnsiConsole.MarkupLine($"New word addeded to dictionary");

            break;
        case "Exit":
            message = new()
            {
                Code = MessageCode.Close
            };

            await writer.WriteLineAsync(JsonSerializer.Serialize(message));
            await writer.FlushAsync();

            break;
    }
    if (select == "Exit") break;
}    