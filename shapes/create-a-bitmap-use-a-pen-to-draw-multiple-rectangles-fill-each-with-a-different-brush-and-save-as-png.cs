using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 300;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "rectangles.png");

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background
                    graphics.Clear(Color.White);

                    // Define rectangles and corresponding brushes
                    var rects = new[]
                    {
                        new { Rect = new Rectangle(20, 20, 100, 80), Brush = Brushes.Blue },
                        new { Rect = new Rectangle(150, 50, 120, 90), Brush = Brushes.Green },
                        new { Rect = new Rectangle(80, 150, 200, 100), Brush = Brushes.Red }
                    };

                    // Use a single pen for outlines
                    using (Pen outlinePen = Pens.Black)
                    {
                        foreach (var item in rects)
                        {
                            // Fill rectangle
                            graphics.FillRectangle(item.Brush, item.Rect);
                            // Draw rectangle border
                            graphics.DrawRectangle(outlinePen, item.Rect);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Failed to save the image file.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
