using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace AsposeDrawingSample
{
    class Program
    {
        static void Main()
        {
            const int width = 200;
            const int height = 200;
            const string outputFileName = "line.png";

            // Ensure any previous file is removed to avoid false positives
            if (File.Exists(outputFileName))
            {
                File.Delete(outputFileName);
            }

            // Create a bitmap, draw a diagonal line, and save as PNG
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            using (var pen = new Pen(Color.Red, 2))
            {
                // Optional: clear background to white for better visibility
                graphics.Clear(Color.White);

                // Draw a line from top‑left to bottom‑right
                graphics.DrawLine(pen, 0, 0, width - 1, height - 1);

                // Save the image
                bitmap.Save(outputFileName, ImageFormat.Png);
            }

            // Verify that the file was created and has content
            if (!File.Exists(outputFileName))
            {
                Console.Error.WriteLine($"Error: The file '{outputFileName}' was not created.");
                Environment.Exit(1);
            }

            var fileInfo = new FileInfo(outputFileName);
            if (fileInfo.Length == 0)
            {
                Console.Error.WriteLine($"Error: The file '{outputFileName}' is empty.");
                Environment.Exit(1);
            }

            Console.WriteLine($"Success: Image saved to '{outputFileName}' ({fileInfo.Length} bytes).");
        }
    }
}
