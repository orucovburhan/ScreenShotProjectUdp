using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        UdpClient server = new UdpClient(5555);
        Console.WriteLine("Server started. Listening on port 5555...");

        while (true)
        {
            UdpReceiveResult received = await server.ReceiveAsync();
            IPEndPoint clientEndpoint = received.RemoteEndPoint;

            string clientFolder = $"Screenshots/{clientEndpoint.Address}_{clientEndpoint.Port}";
            Directory.CreateDirectory(clientFolder);

            string fileName = Path.Combine(clientFolder, $"screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.png");

            using (MemoryStream ms = new MemoryStream(received.Buffer))
            {
                using (FileStream fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
                {
                    await ms.CopyToAsync(fs);
                }
            }

            Console.WriteLine($"Screenshot received from {clientEndpoint} -> {fileName}");
        }
    }
}