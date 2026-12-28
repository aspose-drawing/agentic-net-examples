using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current working directory)
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "pie_chart.png");

        try
        {
            // Create a 400x400 bitmap with 32‑bit ARGB pixel format
            using (Bitmap bitmap = new Bitmap(400, 400, PixelFormat.Format32bppArgb))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Enable anti‑aliasing for smoother edges
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Define the bounding rectangle for the pies and arcs
                Rectangle bounds = new Rectangle(50, 50, 300, 300);

                // Colors for the four pie sectors
                Color[] sectorColors = new Color[]
                {
                    Color.Red,
                    Color.Green,
                    Color.Blue,
                    Color.Yellow
                };

                // Fill each 90° sector with a different solid brush
                for (int i = 0; i < 4; i++)
                {
                    using (SolidBrush brush = new SolidBrush(sectorColors[i]))
                    {
                        float startAngle = i * 90f;
                        graphics.FillPie(brush, bounds, startAngle, 90f);
                    }
                }

                // Outline each sector with a black arc
                for (int i = 0; i < 4; i++)
                {
                    float startAngle = i * 90f;
                    graphics.DrawArc(Pens.Black, bounds, startAngle, 90f);
                }

                // Save the resulting image as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
