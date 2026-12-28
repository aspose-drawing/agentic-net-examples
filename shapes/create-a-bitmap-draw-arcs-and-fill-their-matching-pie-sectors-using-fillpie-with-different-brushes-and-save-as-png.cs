using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Determine a safe relative path for the output PNG.
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "pie_chart.png");

            // Create a bitmap that will serve as the drawing surface.
            using (var bitmap = new Bitmap(400, 400))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill the background with white.
                graphics.Clear(Color.White);

                // Define the bounding rectangle for all pie sectors.
                var bounds = new Rectangle(50, 50, 300, 300);

                // Define a set of pie sectors with start angle, sweep angle, fill color and border color.
                var sectors = new[]
                {
                    new { Start = 0f,   Sweep = 90f,  Fill = Color.FromArgb(255, 255, 0,   0),   Border = Color.Black }, // Red
                    new { Start = 90f,  Sweep = 60f,  Fill = Color.FromArgb(255, 0,   255, 0),   Border = Color.Black }, // Green
                    new { Start = 150f, Sweep = 120f, Fill = Color.FromArgb(255, 0,   0,   255), Border = Color.Black }, // Blue
                    new { Start = 270f, Sweep = 90f,  Fill = Color.FromArgb(255, 255, 255, 0),   Border = Color.Black }  // Yellow
                };

                // Draw each sector: first fill, then draw the arc outline.
                foreach (var s in sectors)
                {
                    using (var brush = new SolidBrush(s.Fill))
                    {
                        graphics.FillPie(brush, bounds, s.Start, s.Sweep);
                    }

                    using (var pen = new Pen(s.Border, 2))
                    {
                        graphics.DrawArc(pen, bounds, s.Start, s.Sweep);
                    }
                }

                // Save the bitmap as a PNG file.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created successfully.
            if (File.Exists(outputPath))
            {
                var info = new FileInfo(outputPath);
                Console.WriteLine($"Image saved successfully: {outputPath} ({info.Length} bytes)");
            }
            else
            {
                Console.Error.WriteLine("Error: The image file was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report unexpected errors.
            Console.Error.WriteLine($"An unexpected error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
