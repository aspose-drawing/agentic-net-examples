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
            // Prepare a working folder relative to the current directory
            string workFolder = Path.Combine(Directory.GetCurrentDirectory(), "AsposeDrawingDemo");
            Directory.CreateDirectory(workFolder);

            // -----------------------------------------------------------------
            // Step 1: Create a base image (white background) and save it locally
            // -----------------------------------------------------------------
            string baseImagePath = Path.Combine(workFolder, "base.png");
            const int width = 400;
            const int height = 300;

            using (var baseBitmap = new Bitmap(width, height))
            {
                using (var g = Graphics.FromImage(baseBitmap))
                {
                    g.Clear(Color.White);
                }

                // Save the base image (optional, just to demonstrate loading later)
                baseBitmap.Save(baseImagePath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the image, draw a triangle with a linear gradient, and save as PNG
            // -----------------------------------------------------------------
            string outputImagePath = Path.Combine(workFolder, "output.png");

            using (var image = (Bitmap)Image.FromFile(baseImagePath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Define triangle vertices
                    Point[] trianglePoints = new Point[]
                    {
                        new Point(50, 250),   // Bottom‑left
                        new Point(200, 50),   // Top‑center
                        new Point(350, 250)   // Bottom‑right
                    };

                    // Define a rectangle that bounds the triangle for the gradient brush
                    Rectangle gradientRect = new Rectangle(50, 50, 300, 200);

                    // Create a linear gradient brush (red → blue, diagonal)
                    using (var gradientBrush = new LinearGradientBrush(
                               gradientRect,
                               Color.Red,
                               Color.Blue,
                               LinearGradientMode.ForwardDiagonal))
                    {
                        // Fill the triangle
                        graphics.FillPolygon(gradientBrush, trianglePoints);
                    }
                }

                // Save the modified image as PNG
                image.Save(outputImagePath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // Step 3: Verify the output
            // -----------------------------------------------------------------
            if (File.Exists(outputImagePath))
            {
                using (var result = Image.FromFile(outputImagePath))
                {
                    Console.WriteLine($"Successfully created '{outputImagePath}'.");
                    Console.WriteLine($"Image size: {result.Width}x{result.Height} pixels.");
                    Console.WriteLine($"Pixel format: {result.PixelFormat}.");
                }
            }
            else
            {
                Console.Error.WriteLine("Error: Output file was not created.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them and exit with a non‑zero code
            Console.Error.WriteLine($"An unexpected error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
