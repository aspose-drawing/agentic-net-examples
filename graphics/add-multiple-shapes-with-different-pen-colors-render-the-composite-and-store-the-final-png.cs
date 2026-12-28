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
            // Define file names relative to the current directory.
            string currentDir = Directory.GetCurrentDirectory();
            string sourceImagePath = Path.Combine(currentDir, "source.png");
            string outputImagePath = Path.Combine(currentDir, "output.png");

            // -----------------------------------------------------------------
            // Step 1: Create a simple source image that will later be drawn onto
            // the final canvas. This satisfies the requirement to create a local
            // input image before loading it.
            // -----------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(100, 100))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill the background with a light blue color.
                    g.Clear(Color.FromArgb(255, 173, 216, 230)); // LightBlue

                    // Draw a small black diagonal line inside the source image.
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        g.DrawLine(pen, 0, 0, 99, 99);
                    }
                }

                // Save the source bitmap as PNG.
                sourceBitmap.Save(sourceImagePath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // Step 2: Create the final canvas where multiple shapes with
            // different pen colors will be drawn.
            // -----------------------------------------------------------------
            using (var canvas = new Bitmap(400, 400))
            {
                using (var graphics = Graphics.FromImage(canvas))
                {
                    // Fill the canvas with white background.
                    graphics.Clear(Color.White);

                    // 1. Red line.
                    using (var redPen = new Pen(Color.Red, 3))
                    {
                        graphics.DrawLine(redPen, 20, 20, 380, 20);
                    }

                    // 2. Green rectangle.
                    using (var greenPen = new Pen(Color.Green, 4))
                    {
                        graphics.DrawRectangle(greenPen, 50, 50, 150, 100);
                    }

                    // 3. Blue ellipse.
                    using (var bluePen = new Pen(Color.Blue, 5))
                    {
                        graphics.DrawEllipse(bluePen, 250, 50, 120, 80);
                    }

                    // 4. Purple polygon using GraphicsPath.
                    using (var purplePen = new Pen(Color.Purple, 2))
                    using (var path = new GraphicsPath())
                    {
                        path.AddLine(100, 200, 200, 250);
                        path.AddLine(200, 250, 150, 350);
                        path.AddLine(150, 350, 50, 300);
                        path.CloseFigure(); // Close the polygon.
                        graphics.DrawPath(purplePen, path);
                    }

                    // 5. Draw the previously created source image onto the canvas.
                    using (var sourceImg = Image.FromFile(sourceImagePath))
                    {
                        graphics.DrawImage(sourceImg, new Rectangle(250, 200, 100, 100));
                    }
                }

                // Save the final composite image as PNG.
                canvas.Save(outputImagePath, ImageFormat.Png);
            }

            Console.WriteLine($"Composite image successfully saved to: {outputImagePath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the composite image:");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }
}
