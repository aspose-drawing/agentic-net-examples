using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Define output file path (relative to the current directory)
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "translated_gradient.png");

            // Create a bitmap to draw on
            using (Bitmap bitmap = new Bitmap(200, 200))
            {
                // Obtain a Graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background
                    graphics.Clear(Color.White);

                    // Translate the drawing coordinates (e.g., shift right 50px and down 30px)
                    graphics.TranslateTransform(50f, 30f);

                    // Define a linear gradient brush that goes from blue to red
                    using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                        new Rectangle(0, 0, 100, 100),   // rectangle in the translated coordinate space
                        Color.Blue,
                        Color.Red,
                        LinearGradientMode.ForwardDiagonal))
                    {
                        // Fill a rectangle using the gradient brush.
                        // Because of the translation, this rectangle will appear at (50,30) in the final image.
                        graphics.FillRectangle(gradientBrush, 0, 0, 100, 100);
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
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
