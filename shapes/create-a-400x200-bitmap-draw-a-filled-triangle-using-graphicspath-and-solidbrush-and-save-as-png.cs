using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace AsposeDrawingTriangleDemo
{
    internal class Program
    {
        private const int ImageWidth = 400;
        private const int ImageHeight = 200;
        private const string OutputFileName = "triangle.png";

        private static int Main(string[] args)
        {
            try
            {
                // Ensure the output directory exists (current directory is fine)
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), OutputFileName);

                // Create a bitmap with the desired dimensions
                using (Bitmap bitmap = new Bitmap(ImageWidth, ImageHeight))
                {
                    // Obtain a Graphics object for drawing
                    using (Graphics graphics = Graphics.FromImage(bitmap))
                    {
                        // Optional: clear background to white
                        graphics.Clear(Color.White);

                        // Define the three vertices of the triangle
                        Point[] trianglePoints = new Point[]
                        {
                            new Point(0, ImageHeight),          // Bottom‑left
                            new Point(ImageWidth / 2, 0),       // Top‑center
                            new Point(ImageWidth, ImageHeight) // Bottom‑right
                        };

                        // Create a GraphicsPath and add the triangle polygon
                        using (GraphicsPath path = new GraphicsPath())
                        {
                            path.AddPolygon(trianglePoints);

                            // Create a solid brush for filling the triangle
                            using (SolidBrush brush = new SolidBrush(Color.CornflowerBlue))
                            {
                                // Fill the triangle
                                graphics.FillPath(brush, path);
                            }
                        }
                    }

                    // Save the bitmap as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }

                // Verify that the file was created and report its size
                if (File.Exists(OutputFileName))
                {
                    using (Image img = Image.FromFile(OutputFileName))
                    {
                        Console.WriteLine($"Image saved successfully: {OutputFileName}");
                        Console.WriteLine($"Dimensions: {img.Width}x{img.Height} pixels");
                        Console.WriteLine($"Pixel format: {img.PixelFormat}");
                    }
                }
                else
                {
                    Console.Error.WriteLine("Failed to create the output image file.");
                    return 1;
                }

                return 0; // Success
            }
            catch (Exception ex)
            {
                // Report any unexpected errors
                Console.Error.WriteLine("An error occurred while creating the triangle image:");
                Console.Error.WriteLine(ex);
                return 1;
            }
        }
    }
}
