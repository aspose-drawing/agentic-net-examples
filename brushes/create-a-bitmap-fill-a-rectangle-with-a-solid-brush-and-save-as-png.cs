using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        // Define output directory and file name (relative to the executable)
        string outputDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "output");
        string outputFile = Path.Combine(outputDir, "filled_rectangle.png");

        try
        {
            // Ensure the output directory exists
            Directory.CreateDirectory(outputDir);

            // Create a bitmap (200x100) with 32‑bit ARGB pixel format
            using (var bitmap = new Bitmap(200, 100, PixelFormat.Format32bppArgb))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white
                    graphics.Clear(Color.White);

                    // Define a solid brush (e.g., blue)
                    using (var brush = new SolidBrush(Color.Blue))
                    {
                        // Define the rectangle area to fill
                        var rect = new Rectangle(10, 10, 180, 80);

                        // Fill the rectangle
                        graphics.FillRectangle(brush, rect);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created and has content
            if (File.Exists(outputFile))
            {
                long length = new FileInfo(outputFile).Length;
                if (length > 0)
                {
                    Console.WriteLine($"Image successfully saved to '{outputFile}' ({length} bytes).");
                }
                else
                {
                    Console.Error.WriteLine($"Error: File '{outputFile}' was created but is empty.");
                    Environment.Exit(1);
                }
            }
            else
            {
                Console.Error.WriteLine($"Error: File '{outputFile}' was not created.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
