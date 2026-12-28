using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "arc_filled.jpeg");

        try
        {
            // Create a new bitmap (200x200 pixels)
            using (var bitmap = new Bitmap(200, 200))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Create a blue pen for the arc
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        // Define the bounding rectangle for the arc
                        var arcRect = new RectangleF(10, 10, 180, 180);
                        // Draw an arc from 0 to 270 degrees
                        graphics.DrawArc(pen, arcRect, 0, 270);
                    }

                    // Create a semi‑transparent yellow brush
                    using (var brush = new SolidBrush(Color.FromArgb(128, Color.Yellow)))
                    {
                        // Define the ellipse bounds
                        var ellipseRect = new RectangleF(50, 50, 100, 100);
                        // Fill the ellipse
                        graphics.FillEllipse(brush, ellipseRect);
                    }
                }

                // Save the bitmap as a JPEG file
                bitmap.Save(outputPath, ImageFormat.Jpeg);
            }

            // Verify that the file was created and has content
            if (File.Exists(outputPath))
            {
                long length = new FileInfo(outputPath).Length;
                if (length > 0)
                {
                    Console.WriteLine($"Image successfully saved to '{outputPath}' ({length} bytes).");
                }
                else
                {
                    Console.Error.WriteLine($"File '{outputPath}' was created but is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Failed to create the output file at '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
