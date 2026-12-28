using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define image size and stripe thickness
        const int width = 400;
        const int height = 400;
        const int stripeThickness = 50;

        // Output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "gradient_stripe.png");

        try
        {
            // Create a new bitmap
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Fill the background with white
                    graphics.Clear(Color.White);

                    // Define the four points of the diagonal stripe polygon
                    Point[] stripePoints = new Point[]
                    {
                        new Point(0, 0),
                        new Point(stripeThickness, 0),
                        new Point(width, height - stripeThickness),
                        new Point(width, height)
                    };

                    // Create a linear gradient brush that runs from top‑left to bottom‑right
                    using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                        new Rectangle(0, 0, width, height),
                        Color.Blue,
                        Color.Red,
                        LinearGradientMode.ForwardDiagonal))
                    {
                        // Fill the diagonal stripe with the gradient
                        graphics.FillPolygon(gradientBrush, stripePoints);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            // Exit with a non‑zero code to indicate failure
            Environment.Exit(1);
        }
    }
}
