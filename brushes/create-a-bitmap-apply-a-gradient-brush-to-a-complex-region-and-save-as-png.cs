using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 300;
        const int height = 200;
        string outputFile = Path.Combine(Environment.CurrentDirectory, "gradient_region.png");

        try
        {
            // Create a bitmap with 32‑bit ARGB pixel format
            using (Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Obtain a graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background
                    graphics.Clear(Color.White);

                    // Build a complex region: rectangle + ellipse
                    using (GraphicsPath path = new GraphicsPath())
                    {
                        // Add a rectangle
                        path.AddRectangle(new Rectangle(20, 20, 160, 120));
                        // Add an overlapping ellipse
                        path.AddEllipse(new Rectangle(80, 60, 120, 120));

                        using (Region complexRegion = new Region())
                        {
                            complexRegion.Union(path);

                            // Create a diagonal linear gradient brush
                            using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                                new Rectangle(0, 0, width, height),
                                Color.Blue,
                                Color.Yellow,
                                LinearGradientMode.ForwardDiagonal))
                            {
                                // Fill the complex region with the gradient
                                graphics.FillRegion(gradientBrush, complexRegion);
                            }

                            // Optional: draw the outline of the region
                            using (Pen outlinePen = new Pen(Color.Black, 2))
                            {
                                graphics.DrawPath(outlinePen, path);
                            }
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created and has content
            if (File.Exists(outputFile))
            {
                long fileSize = new FileInfo(outputFile).Length;
                if (fileSize > 0)
                {
                    Console.WriteLine($"Image successfully saved to '{outputFile}' ({fileSize} bytes).");
                }
                else
                {
                    Console.Error.WriteLine($"File '{outputFile}' was created but is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Failed to create the output file '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors
            Console.Error.WriteLine("An error occurred while creating the gradient region image:");
            Console.Error.WriteLine(ex);
        }
    }
}
