using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define relative paths for the sample input and output images
        string workDir = Path.Combine(Environment.CurrentDirectory, "output");
        string inputPath = Path.Combine(workDir, "input.png");
        string outputPath = Path.Combine(workDir, "bordered.png");

        try
        {
            // Ensure the working directory exists
            Directory.CreateDirectory(workDir);

            // -----------------------------------------------------------------
            // Step 1: Create a simple sample PNG image to work with
            // -----------------------------------------------------------------
            const int width = 200;
            const int height = 200;

            using (var sampleBitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            using (var g = Graphics.FromImage(sampleBitmap))
            {
                // Fill background with a light gray color
                using (var backgroundBrush = new SolidBrush(Color.LightGray))
                {
                    g.FillRectangle(backgroundBrush, 0, 0, width, height);
                }

                // Draw some text to make the image recognizable
                using (var textBrush = new SolidBrush(Color.Black))
                using (var font = new Font("Arial", 16))
                {
                    g.DrawString("Sample", font, textBrush, new PointF(50, 80));
                }

                // Save the generated image as PNG
                sampleBitmap.Save(inputPath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the PNG, draw an olive border, and save the result
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(inputPath))
            using (var graphics = Graphics.FromImage(bitmap))
            using (var pen = new Pen(Color.Olive, 6f))
            {
                // Adjust rectangle to stay inside the image bounds considering pen width
                float halfPen = pen.Width / 2f;
                var rect = new RectangleF(
                    halfPen,
                    halfPen,
                    bitmap.Width - pen.Width,
                    bitmap.Height - pen.Width);

                graphics.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);

                // Save the modified image
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Border added successfully. Output saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report the error and exit with a non‑zero code
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }
}
