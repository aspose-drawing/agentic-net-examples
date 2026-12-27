using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        // Define output file path relative to the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "shapes.png");

        try
        {
            // Create a bitmap with a specific size
            using (var bitmap = new Bitmap(400, 300))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Fill a rectangle with a light blue brush
                    using (var rectBrush = new SolidBrush(Color.LightBlue))
                    {
                        var rect = new RectangleF(50, 50, 150, 100);
                        graphics.FillRectangle(rectBrush, rect);
                    }

                    // Fill an ellipse with a light coral brush
                    using (var ellipseBrush = new SolidBrush(Color.LightCoral))
                    {
                        var ellipseRect = new RectangleF(250, 50, 100, 150);
                        graphics.FillEllipse(ellipseBrush, ellipseRect);
                    }

                    // Draw an arc using a dark green pen
                    var arcRect = new RectangleF(100, 180, 200, 80);
                    graphics.DrawArc(Pens.DarkGreen, arcRect, 0, 180);
                }

                // Save the bitmap as a PNG file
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
            // Report any errors without swallowing them
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
