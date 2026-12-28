using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 300;
        const int height = 300;
        const string outputFile = "clipped_arc.png";

        try
        {
            // Create a new bitmap with default 32bpp ARGB format
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Define a clipping region – a circle centered in the bitmap
                    using (var clipPath = new GraphicsPath())
                    {
                        // Add an ellipse that will serve as the clipping shape
                        clipPath.AddEllipse(50, 50, width - 100, height - 100);

                        // Apply the clipping region to the graphics surface
                        graphics.SetClip(clipPath, CombineMode.Replace);
                    }

                    // Create a blue pen with a thickness of 3 pixels
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        // Define the rectangle that bounds the arc (larger than the clip to demonstrate clipping)
                        var arcBounds = new Rectangle(0, 0, width, height);

                        // Draw an arc: start at 45 degrees, sweep 270 degrees
                        graphics.DrawArc(pen, arcBounds, 45, 270);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created
            if (File.Exists(outputFile))
            {
                Console.WriteLine($"Image successfully saved to '{Path.GetFullPath(outputFile)}'.");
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
