using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 300;
        const string outputPath = "arc_output.png";

        try
        {
            // Create a bitmap with the desired size.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white.
                    graphics.Clear(Color.White);

                    // First arc: red, thick.
                    using (var redPen = new Pen(Color.Red, 5))
                    {
                        // Draw an arc inside a rectangle.
                        var rect1 = new RectangleF(50, 50, 300, 200);
                        float startAngle1 = 0f;
                        float sweepAngle1 = 180f; // half circle
                        graphics.DrawArc(redPen, rect1, startAngle1, sweepAngle1);
                    }

                    // Second arc: blue, thinner, overlapping the first.
                    using (var bluePen = new Pen(Color.Blue, 2))
                    {
                        var rect2 = new RectangleF(100, 100, 200, 100);
                        float startAngle2 = 90f;
                        float sweepAngle2 = 270f; // three quarters
                        graphics.DrawArc(bluePen, rect2, startAngle2, sweepAngle2);
                    }
                }

                // Save the bitmap as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created.
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Image successfully saved to '{Path.GetFullPath(outputPath)}'.");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
