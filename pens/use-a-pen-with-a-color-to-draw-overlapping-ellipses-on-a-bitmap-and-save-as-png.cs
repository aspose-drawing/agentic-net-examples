using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.IO;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 300;
        const string outputPath = "overlapping_ellipses.png";

        try
        {
            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Define two overlapping rectangles for the ellipses
                    var rect1 = new Rectangle(50, 50, 200, 150);
                    var rect2 = new Rectangle(150, 80, 200, 150);

                    // Draw the outlines
                    graphics.DrawEllipse(Pens.Blue, rect1);
                    graphics.DrawEllipse(Pens.Red, rect2);

                    // Fill the ellipses with semi‑transparent brushes
                    using (var brush1 = new SolidBrush(Color.FromArgb(128, Color.Green)))
                    {
                        graphics.FillEllipse(brush1, rect1);
                    }

                    using (var brush2 = new SolidBrush(Color.FromArgb(128, Color.Yellow)))
                    {
                        graphics.FillEllipse(brush2, rect2);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created
            if (File.Exists(outputPath))
            {
                var info = new FileInfo(outputPath);
                Console.WriteLine($"Image saved successfully: {outputPath} ({info.Length} bytes)");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output image file.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report exception details
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
