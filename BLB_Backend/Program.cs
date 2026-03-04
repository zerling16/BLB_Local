using System.Net;

class Program
{
    static async Task Main()
    {

        var apiClient = new ApiClient();
        var nfcService = new NfcService(apiClient);

        // Start HTTP listener
        var listener = new HttpListener();
        listener.Prefixes.Add("http://localhost:5000/");
        listener.Start();
        Console.WriteLine("Server running on http://localhost:5000/");

        var wsService = new WebSocketService();
        byte[]? lastUid = null;

        // NFC polling task
        _ = Task.Run(async () =>
        {
            while (true)
            {
                try
                {
                    var card = await nfcService.ReadCard(lastUid);
                    if (card != null)
                    {
                        lastUid = Array.ConvertAll(card.Uid.Split('-'), s => Convert.ToByte(s, 16));
                        Console.WriteLine($"Card Read: {card.Uid}");
                        await wsService.Send(card);
                    }
                }
                catch { }

                await Task.Delay(200);
            }
        });

        // WebSocket loop
        while (true)
        {
            var ctx = await listener.GetContextAsync();
            _ = wsService.AcceptClient(ctx);
        }
    }
}
