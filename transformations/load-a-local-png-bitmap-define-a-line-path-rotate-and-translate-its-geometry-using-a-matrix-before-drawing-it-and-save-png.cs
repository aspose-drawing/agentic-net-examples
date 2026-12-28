using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names relative to the current directory
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "input.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        // -----------------------------------------------------------------
        // Step 1: Create a simple source PNG image if it does not already exist
        // -----------------------------------------------------------------
        if (!File.Exists(inputPath))
        {
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.White);
                    using (var brush = new SolidBrush(Color.LightCoral))
                    {
                        g.FillEllipse(brush, 50, 50, 100, 100);
                    }
                }

                sourceBitmap.Save(inputPath, ImageFormat.Png);
                Console.WriteLine($"Created sample input image at: {inputPath}");
            }
        }

        // -----------------------------------------------------------------
        // Step 2: Load the PNG bitmap, define a line path, transform it,
        //         draw it onto the bitmap, and save the result.
        // -----------------------------------------------------------------
        using (var bitmap = (Bitmap)Image.FromFile(inputPath))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Optional: improve visual quality
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Define a simple horizontal line path (from (0,0) to (100,0))
                using (var linePath = new GraphicsPath())
                {
                    linePath.StartFigure();
                    linePath.AddLine(0f, 0f, 100f, 0f);
                    linePath.CloseFigure();

                    // Create a transformation matrix: rotate 45° then translate (50,50)
                    using (var transform = new Matrix())
                    {
                        transform.Rotate(45f);          // Rotate around the origin
                        transform.Translate(50f, 50f); // Then move the line

                        // Apply the transformation to the path geometry
                        linePath.Transform(transform);
                    }

                    // Draw the transformed line onto the bitmap
                    using (var pen = new Pen(Color.Blue, 3f))
                    {
                        graphics.DrawPath(pen, linePath);
                    }
                }
            }

            // Save the modified bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
            Console.WriteLine($"Transformed image saved at: {outputPath}");
        }

        // Indicate successful completion
        Console.WriteLine("Processing completed without errors.");
    }
}
