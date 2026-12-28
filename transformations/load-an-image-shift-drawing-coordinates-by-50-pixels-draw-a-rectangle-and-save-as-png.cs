using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare working directory (relative to the executable)
            string workDir = Path.Combine(Directory.GetCurrentDirectory(), "DemoImages");
            Directory.CreateDirectory(workDir);

            string sourcePath = Path.Combine(workDir, "source.bmp");
            string resultPath = Path.Combine(workDir, "result.png");

            // -----------------------------------------------------------------
            // Step 1: Create a simple source bitmap and save it locally.
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(bitmap))
                {
                    // Fill background
                    g.Clear(Color.LightGray);

                    // Draw a diagonal line for visual reference
                    using (var linePen = new Pen(Color.DarkGray, 2))
                    {
                        g.DrawLine(linePen, 0, 0, 199, 199);
                    }
                }

                // Save the bitmap in BMP format (any format works as source)
                bitmap.Save(sourcePath, ImageFormat.Bmp);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the image, shift drawing coordinates, draw a rectangle,
            //         and save the result as PNG.
            // -----------------------------------------------------------------
            using (var image = Image.FromFile(sourcePath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Shift the origin by (50, 50) pixels
                    graphics.TranslateTransform(50, 50);

                    // Draw a blue rectangle at the new origin
                    using (var rectPen = new Pen(Color.Blue, 3))
                    {
                        graphics.DrawRectangle(rectPen, 0, 0, 100, 100);
                    }
                }

                // Save the modified image as PNG
                image.Save(resultPath, ImageFormat.Png);
            }

            Console.WriteLine($"Processing completed. Result saved to: {resultPath}");
        }
        catch (Exception ex)
        {
            // Report errors without swallowing them
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
