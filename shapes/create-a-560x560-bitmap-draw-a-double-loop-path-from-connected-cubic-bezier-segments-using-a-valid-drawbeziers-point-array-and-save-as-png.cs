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
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "double_loop.png");

        try
        {
            // Create a bitmap to draw on
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Clear background to white
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.White);

                    // Define points for a double‑loop (figure‑8) using two cubic Bézier segments.
                    // The array length must be 3*n + 1 (here n = 2 → 7 points).
                    PointF[] points = new PointF[]
                    {
                        new PointF(140, 280),   // Start point (center left)
                        new PointF(140,  80),   // Control point 1 (upper left)
                        new PointF(420,  80),   // Control point 2 (upper right)
                        new PointF(420, 280),   // End of first loop (center right)

                        new PointF(420, 480),   // Control point 1 of second loop (lower right)
                        new PointF(140, 480),   // Control point 2 of second loop (lower left)
                        new PointF(140, 280)    // End point (back to start)
                    };

                    // Draw the Bézier path using a blue pen of width 4
                    using (Pen pen = new Pen(Color.Blue, 4))
                    {
                        g.DrawBeziers(pen, points);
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
                Console.Error.WriteLine("Failed to create the output image file.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
