using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

class Program
{
    [STAThread] 
    static async Task Main()
    {
        UdpClient client = new UdpClient();
        string serverIP = "127.0.0.1";
        int serverPort = 5555;

        Console.WriteLine("Press ENTER to send screenshot...");
        while (true)
        {
            Console.ReadLine();

            Rectangle bounds = Screen.PrimaryScreen.Bounds;
            using Bitmap screenshot = new Bitmap(bounds.Width, bounds.Height);
            using (Graphics g = Graphics.FromImage(screenshot))
            {
                g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
            }
            byte[] imageBytes;
            using (MemoryStream ms = new MemoryStream())
            {
                screenshot.Save(ms, ImageFormat.Png);
                imageBytes = ms.ToArray();
            }

            await client.SendAsync(imageBytes, imageBytes.Length, serverIP, serverPort);
            Console.WriteLine("Screenshot sent!");
        }
    }
}
