using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path relative to the current directory
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "bezier_loop.png");

        try
        {
            // Create a 600x400 bitmap
            using (Bitmap bitmap = new Bitmap(600, 400))
            {
                // Obtain a graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with white
                    graphics.Clear(Color.White);

                    // Create a blue pen with a reasonable thickness
                    using (Pen pen = new Pen(Color.Blue, 3))
                    {
                        // First half of the loop (top)
                        graphics.DrawBezier(
                            pen,
                            new PointF(100, 200),   // start point (left middle)
                            new PointF(100, 50),    // first control point (top left)
                            new PointF(500, 50),    // second control point (top right)
                            new PointF(500, 200));  // end point (right middle)

                        // Second half of the loop (bottom)
                        graphics.DrawBezier(
                            pen,
                            new PointF(500, 200),   // start point (right middle)
                            new PointF(500, 350),   // first control point (bottom right)
                            new PointF(100, 350),   // second control point (bottom left)
                            new PointF(100, 200));  // end point (left middle)
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created
            if (File.Exists(outputFile))
            {
                Console.WriteLine($"Bezier loop image successfully saved to: {outputFile}");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors clearly
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
