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
        string outputPath = Path.Combine(Environment.CurrentDirectory, "gradient_ellipse.png");

        try
        {
            // Create a bitmap with the desired dimensions
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Define a linear gradient brush that transitions from blue to red
                    using (var gradientBrush = new LinearGradientBrush(
                        new Rectangle(0, 0, width, height),
                        Color.Blue,
                        Color.Red,
                        LinearGradientMode.ForwardDiagonal))
                    {
                        // Define the bounding rectangle for the ellipse
                        var ellipseRect = new RectangleF(
                            width * 0.1f,
                            height * 0.1f,
                            width * 0.8f,
                            height * 0.8f);

                        // Fill the ellipse with the gradient brush
                        graphics.FillEllipse(gradientBrush, ellipseRect);
                    }
                }

                // Save the bitmap as a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
        }
    }
}
