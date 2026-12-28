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
            // Create a sample input image in the current directory.
            const string inputFile = "input.png";
            CreateSampleInputImage(inputFile);

            // Process the image: scale, overlay curved lines, and save as PNG.
            const string outputFile = "output.png";
            ProcessImage(inputFile, outputFile);

            Console.WriteLine($"Image processing completed successfully. Output saved to \"{outputFile}\".");
        }
        catch (Exception ex)
        {
            // Let the exception surface with a clear message – do not swallow it.
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }

    /// <summary>
    /// Generates a simple bitmap with a filled ellipse and saves it as PNG.
    /// </summary>
    private static void CreateSampleInputImage(string path)
    {
        const int width = 200;
        const int height = 200;

        using (var bitmap = new Bitmap(width, height))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Background
                graphics.Clear(Color.LightGray);

                // Filled ellipse
                using (var brush = new SolidBrush(Color.CornflowerBlue))
                {
                    graphics.FillEllipse(brush, 20, 20, width - 40, height - 40);
                }

                // Outline of the ellipse
                using (var pen = new Pen(Color.DarkBlue, 3))
                {
                    graphics.DrawEllipse(pen, 20, 20, width - 40, height - 40);
                }
            }

            // Save as PNG.
            bitmap.Save(path, ImageFormat.Png);
        }
    }

    /// <summary>
    /// Loads an image, scales it, draws a curved line on top, and saves the result as PNG.
    /// </summary>
    private static void ProcessImage(string inputPath, string outputPath)
    {
        // Load the original image.
        using (var original = new Bitmap(inputPath))
        {
            // Define scaling factor.
            const int scaleFactor = 2;
            int newWidth = original.Width * scaleFactor;
            int newHeight = original.Height * scaleFactor;

            // Create a new bitmap for the scaled image.
            using (var scaled = new Bitmap(newWidth, newHeight))
            {
                using (var graphics = Graphics.FromImage(scaled))
                {
                    // High‑quality scaling.
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.DrawImage(original, new Rectangle(0, 0, newWidth, newHeight));

                    // Prepare a curved path (cubic Bezier).
                    using (var path = new GraphicsPath())
                    {
                        PointF start = new PointF(newWidth * 0.1f, newHeight * 0.5f);
                        PointF ctrl1 = new PointF(newWidth * 0.3f, newHeight * 0.1f);
                        PointF ctrl2 = new PointF(newWidth * 0.7f, newHeight * 0.9f);
                        PointF end = new PointF(newWidth * 0.9f, newHeight * 0.5f);
                        path.AddBezier(start, ctrl1, ctrl2, end);

                        // Draw the curve with a thick red pen.
                        using (var pen = new Pen(Color.Red, 5))
                        {
                            pen.StartCap = LineCap.Round;
                            pen.EndCap = LineCap.Round;
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the final image as PNG.
                scaled.Save(outputPath, ImageFormat.Png);
            }
        }
    }
}
