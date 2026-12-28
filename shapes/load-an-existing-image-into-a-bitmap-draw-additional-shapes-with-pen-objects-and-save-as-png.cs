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
        try
        {
            // Prepare directories
            string baseDir = Directory.GetCurrentDirectory();
            string outputDir = Path.Combine(baseDir, "output");
            Directory.CreateDirectory(outputDir);

            // Step 1: Create a simple source bitmap and save it locally
            string sourcePath = Path.Combine(outputDir, "source.png");
            CreateSourceImage(sourcePath, 200, 200, Color.LightGray);

            // Step 2: Load the existing image into a Bitmap
            using (Bitmap bitmap = new Bitmap(sourcePath))
            {
                // Step 3: Obtain a Graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: improve rendering quality
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    // Step 4: Draw additional shapes using Pen objects
                    using (Pen redPen = new Pen(Color.Red, 3))
                    {
                        // Draw a rectangle
                        graphics.DrawRectangle(redPen, 20, 20, 160, 120);
                    }

                    using (Pen bluePen = new Pen(Color.Blue, 2))
                    {
                        // Draw an ellipse inside the rectangle
                        graphics.DrawEllipse(bluePen, 20, 20, 160, 120);
                    }

                    using (Pen greenPen = new Pen(Color.Green, 4))
                    {
                        // Draw a diagonal line
                        graphics.DrawLine(greenPen, 20, 20, 180, 140);
                    }

                    using (Pen orangePen = new Pen(Color.Orange, 2))
                    {
                        // Draw an arc (quarter of a circle)
                        RectangleF arcRect = new RectangleF(60, 60, 80, 80);
                        graphics.DrawArc(orangePen, arcRect, 0, 180);
                    }
                }

                // Step 5: Save the modified bitmap as PNG
                string resultPath = Path.Combine(outputDir, "result.png");
                bitmap.Save(resultPath, ImageFormat.Png);

                // Verify that the file was written
                if (File.Exists(resultPath))
                {
                    Console.WriteLine($"Image successfully saved to: {resultPath}");
                }
                else
                {
                    Console.Error.WriteLine("Failed to save the resulting image.");
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors clearly
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }

    /// <summary>
    /// Creates a solid‑color bitmap and saves it to the specified path.
    /// </summary>
    private static void CreateSourceImage(string path, int width, int height, Color background)
    {
        using (Bitmap bmp = new Bitmap(width, height))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(background);
            }

            // Ensure the directory exists
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            bmp.Save(path, ImageFormat.Png);
        }

        if (!File.Exists(path))
            throw new IOException($"Failed to create source image at '{path}'.");
    }
}
