using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 560;
        const int height = 560;
        string outputPath = Path.Combine(Environment.CurrentDirectory, "bezier.png");

        try
        {
            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background
                    graphics.Clear(Color.White);

                    // Define a blue pen
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        // First Bezier segment (top‑right to bottom‑center)
                        PointF pt1 = new PointF(width * 0.5f, height * 0.1f); // start
                        PointF pt2 = new PointF(width * 0.9f, height * 0.0f); // control 1
                        PointF pt3 = new PointF(width * 0.9f, height * 0.8f); // control 2
                        PointF pt4 = new PointF(width * 0.5f, height * 0.9f); // end
                        graphics.DrawBezier(pen, pt1, pt2, pt3, pt4);

                        // Second Bezier segment (bottom‑center back to start) to close the loop
                        PointF pt5 = new PointF(width * 0.1f, height * 0.8f); // control 1
                        PointF pt6 = new PointF(width * 0.1f, height * 0.0f); // control 2
                        PointF pt7 = pt1;                                   // end (same as start)
                        graphics.DrawBezier(pen, pt4, pt5, pt6, pt7);
                    }
                }

                // Save as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was written
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Bezier loop saved successfully to: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the PNG file.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
