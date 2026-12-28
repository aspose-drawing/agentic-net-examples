using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Output file path
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "rounded_gradient.png");

        const int width = 400;
        const int height = 200;
        const int cornerRadius = 30;

        try
        {
            // Create bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Get graphics surface
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.White);

                    // Build rounded rectangle path
                    using (var path = new GraphicsPath())
                    {
                        path.AddArc(0, 0, cornerRadius * 2, cornerRadius * 2, 180, 90);
                        path.AddArc(width - cornerRadius * 2, 0, cornerRadius * 2, cornerRadius * 2, 270, 90);
                        path.AddArc(width - cornerRadius * 2, height - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 0, 90);
                        path.AddArc(0, height - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 90, 90);
                        path.CloseFigure();

                        // Apply vertical gradient brush
                        using (var gradientBrush = new LinearGradientBrush(
                            new Rectangle(0, 0, width, height),
                            Color.LightBlue,
                            Color.DarkBlue,
                            LinearGradientMode.Vertical))
                        {
                            graphics.FillPath(gradientBrush, path);
                        }
                    }
                }

                // Save as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify file creation
            if (File.Exists(outputPath))
            {
                var fileInfo = new FileInfo(outputPath);
                Console.WriteLine($"Image successfully saved to '{outputPath}' ({fileInfo.Length} bytes).");
            }
            else
            {
                Console.Error.WriteLine("Error: The image file was not created.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
