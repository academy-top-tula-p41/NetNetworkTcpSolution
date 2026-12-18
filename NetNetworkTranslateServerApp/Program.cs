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

    while(true)
    {
        using TcpClient client = await listener.AcceptTcpClientAsync();
        Panel clientInfoPanel =
            new Panel($"End Point: [magenta]{client.Client.RemoteEndPoint}[/]")
                .Header("Client Info");
        AnsiConsole.Write(clientInfoPanel);

        NetworkStream stream = client.GetStream();
        using StreamWriter writer = new StreamWriter(stream);
        using StreamReader reader = new StreamReader(stream);

        while(true)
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
                    break;
                default:
                    break;
            }
        }
        client.Close();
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