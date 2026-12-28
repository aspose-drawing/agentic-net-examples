using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 300;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ellipse.png");

        try
        {
            // Create a bitmap and obtain a graphics object from it
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Clear background to white
                graphics.Clear(Color.White);

                // Define bounds for the ellipse
                var bounds = new RectangleF(0, 0, width, height);

                // Create a diagonal gradient brush from blue to red
                using (var gradientBrush = new LinearGradientBrush(
                    bounds,
                    Color.Blue,
                    Color.Red,
                    LinearGradientMode.ForwardDiagonal))
                {
                    // Fill the ellipse with the gradient brush
                    graphics.FillEllipse(gradientBrush, bounds);
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created
            if (File.Exists(outputPath))
                Console.WriteLine($"Ellipse image successfully saved to: {outputPath}");
            else
                Console.Error.WriteLine("Failed to create the PNG file.");
        }
        catch (Exception ex)
        {
            // Report any errors that occurred during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
