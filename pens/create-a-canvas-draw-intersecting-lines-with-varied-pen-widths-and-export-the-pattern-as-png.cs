using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 400;
        const string outputFile = "intersecting-lines.png";

        try
        {
            // Create a bitmap that will serve as the canvas
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white
                    graphics.Clear(Color.White);

                    // Create pens with different colors and widths
                    using (var penThin = new Pen(Color.Blue, 1f))
                    using (var penMedium = new Pen(Color.Red, 4f))
                    using (var penThick = new Pen(Color.Green, 8f))
                    {
                        // Draw a thin diagonal line (top‑left to bottom‑right)
                        graphics.DrawLine(penThin, 0, 0, width, height);

                        // Draw a medium diagonal line (bottom‑left to top‑right)
                        graphics.DrawLine(penMedium, 0, height, width, 0);

                        // Draw a thick vertical line through the centre
                        graphics.DrawLine(penThick, width / 2, 0, width / 2, height);
                    }

                    // Save the result as PNG
                    bitmap.Save(outputFile, ImageFormat.Png);
                }
            }

            // Verify that the file was created and is not empty
            if (File.Exists(outputFile))
            {
                var fileInfo = new FileInfo(outputFile);
                if (fileInfo.Length > 0)
                {
                    Console.WriteLine($"Image successfully saved to '{Path.GetFullPath(outputFile)}' ({fileInfo.Length} bytes).");
                }
                else
                {
                    Console.Error.WriteLine("Error: The output file was created but is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine("Error: The output file was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
