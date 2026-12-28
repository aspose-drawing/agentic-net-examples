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
        const int height = 400;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "clipped_output.png");

        try
        {
            // Create a bitmap that will hold the drawing
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill the background with white
                    graphics.Clear(Color.White);

                    // Build a circular clipping region
                    using (var clipPath = new GraphicsPath())
                    {
                        // Add an ellipse that leaves a margin around the edges
                        clipPath.AddEllipse(50, 50, width - 100, height - 100);

                        using (var clipRegion = new Region(clipPath))
                        {
                            // Apply the clipping region to the graphics surface
                            graphics.Clip = clipRegion;

                            // Draw a thick red rectangle that extends beyond the clipping bounds
                            using (var redPen = new Pen(Color.Red, 5))
                            {
                                graphics.DrawRectangle(redPen, 0, 0, width, height);
                            }

                            // Fill a semi‑transparent blue ellipse (will be clipped)
                            using (var blueBrush = new SolidBrush(Color.FromArgb(128, 0, 0, 255)))
                            {
                                graphics.FillEllipse(blueBrush, 0, 0, width, height);
                            }

                            // Draw a green diagonal line across the image
                            using (var greenPen = new Pen(Color.Green, 3))
                            {
                                graphics.DrawLine(greenPen, 0, height, width, 0);
                            }
                        }
                    }
                }

                // Save the result as a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was written
            if (File.Exists(outputPath))
            {
                var info = new FileInfo(outputPath);
                Console.WriteLine($"Image saved successfully to: {outputPath}");
                Console.WriteLine($"File size: {info.Length} bytes");
            }
            else
            {
                Console.Error.WriteLine("Error: The image file was not created.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An unexpected error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
