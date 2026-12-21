// Translate Server
using NetNetworkTranslateServerApp;
using Spectre.Console;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;

Dictionary<string, string> wordsDictionary = new()
{
    { "table", "стол" },
    { "red", "красный" },
    { "welcome", "добро пожаловать" },
};


int port = 8000;
TcpListener listener = new(IPAddress.Any, port);

try
{
    listener.Start();
    Panel serverInfoPanel = new Panel($"End Point: [cyan]{listener.LocalEndpoint}[/]")
                                .Header("Server Info");
    AnsiConsole.Write(serverInfoPanel);

    while(true) // global loop listener
    {
        TcpClient client = await listener.AcceptTcpClientAsync();
        Panel clientInfoPanel =
            new Panel($"End Point: [magenta]{client.Client.RemoteEndPoint}[/]")
                .Header("Client Info");
        AnsiConsole.Write(clientInfoPanel);

        Task.Run(async () => await TaskClientAsync(client));
    }

}
catch(Exception ex)
{
    AnsiConsole.MarkupLine($"[red]<error>[/] {ex.Message}");
}
finally
{
    listener.Stop();
}




async Task TaskClientAsync(TcpClient client)
{
    NetworkStream stream = client.GetStream();
    using StreamWriter writer = new StreamWriter(stream);
    using StreamReader reader = new StreamReader(stream);

    while (true) // loop for one client
    {
        var request = await reader.ReadLineAsync();

        if (request is null)
            break;

        Message? message = JsonSerializer.Deserialize<Message>(request);
        if (message!.Code == MessageCode.Close)
            break;

        switch (message.Code)
        {
            case MessageCode.Translate:
                string word = message.Text;
                AnsiConsole.MarkupLine($"[green]<request>[/] word: {word}");

                if (word is null || !wordsDictionary.TryGetValue(word, out var wordTranslate))
                    wordTranslate = "Not Found Translate";

                AnsiConsole.MarkupLine($"[blue]<response>[/] translate: {wordTranslate}");

                message = new()
                {
                    Text = wordTranslate,
                };

                var response = JsonSerializer.Serialize<Message>(message);
                await writer.WriteLineAsync(response);
                await writer.FlushAsync();

                break;

            case MessageCode.Add:
                string wordTranslateNew = message.Text;
                var dictItem = wordTranslateNew.Split(':');
                wordsDictionary.Add(dictItem[0], dictItem[1]);

                AnsiConsole.MarkupLine($"[yellow]<add new word>[/] word: {dictItem[0]}, translate: {dictItem[1]}");

                response = JsonSerializer.Serialize<Message>(message);
                await writer.WriteLineAsync(response);
                await writer.FlushAsync();

                break;
            default:
                break;
        }
    }
    client.Close();
}