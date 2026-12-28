using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace AsposeDrawingExample
{
    class Program
    {
        static int Main(string[] args)
        {
            const int width = 200;
            const int height = 150;
            const string outputFileName = "ellipse.png";

            try
            {
                // Create a bitmap with a white background
                using (var bitmap = new Bitmap(width, height))
                {
                    // Fill the background (optional, default is transparent)
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        graphics.Clear(Color.White);

                        // Create a purple pen with a reasonable thickness
                        using (var pen = new Pen(Color.Purple, 3))
                        {
                            // Draw an ellipse with non‑uniform dimensions
                            // (x, y, width, height) where width != height
                            graphics.DrawEllipse(pen, 10, 20, 180, 100);
                        }

                        // Save the bitmap as PNG using the Aspose.Drawing ImageFormat
                        bitmap.Save(outputFileName, ImageFormat.Png);
                    }
                }

                // Verify that the file was created and is not empty
                if (!File.Exists(outputFileName))
                {
                    Console.Error.WriteLine($"Error: The file '{outputFileName}' was not created.");
                    return 1;
                }

                var fileInfo = new FileInfo(outputFileName);
                if (fileInfo.Length == 0)
                {
                    Console.Error.WriteLine($"Error: The file '{outputFileName}' is empty.");
                    return 1;
                }

                Console.WriteLine($"Success: Ellipse image saved to '{outputFileName}' ({fileInfo.Length} bytes).");
                return 0;
            }
            catch (Exception ex)
            {
                // Do not swallow exceptions; report and exit with error code
                Console.Error.WriteLine($"Unhandled exception: {ex.GetType().Name} - {ex.Message}");
                Console.Error.WriteLine(ex.StackTrace);
                return 1;
            }
        }
    }
}
