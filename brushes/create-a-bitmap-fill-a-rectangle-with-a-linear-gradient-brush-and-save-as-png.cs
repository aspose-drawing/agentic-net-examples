using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        const int width = 400;
        const int height = 200;
        const string outputFileName = "gradient.png";

        try
        {
            // Determine output path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);

            // Create bitmap and graphics objects
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                var rect = new Rectangle(0, 0, width, height);

                // Fill rectangle with horizontal gradient from Red to Blue
                using (var brush = new LinearGradientBrush(rect, Color.Red, Color.Blue, LinearGradientMode.Horizontal))
                {
                    graphics.FillRectangle(brush, rect);
                }

                // Draw a black border around the rectangle
                using (var pen = new Pen(Color.Black, 2))
                {
                    graphics.DrawRectangle(pen, rect);
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image saved successfully to: {outputPath}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            return 1;
        }
    }
}
