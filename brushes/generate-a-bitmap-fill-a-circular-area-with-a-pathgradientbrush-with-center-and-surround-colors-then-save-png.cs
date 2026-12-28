using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 300;
        const int height = 300;
        const string outputFile = "circular_gradient.png";

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background
                    graphics.Clear(Color.White);

                    // Define the rectangle that will contain the circle
                    var circleRect = new Rectangle(50, 50, 200, 200);

                    // Create a path that describes the circle (ellipse with equal width/height)
                    using (var path = new GraphicsPath())
                    {
                        path.AddEllipse(circleRect);

                        // Create a PathGradientBrush based on the path
                        using (var brush = new PathGradientBrush(path))
                        {
                            // Set the center color and the surrounding color(s)
                            brush.CenterColor = Color.Yellow;
                            brush.SurroundColors = new[] { Color.Red };

                            // Fill the circular area with the gradient brush
                            graphics.FillEllipse(brush, circleRect);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Image saved successfully to '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the gradient image:");
            Console.Error.WriteLine(ex);
        }
    }
}
