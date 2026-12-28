using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path relative to the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "combined_image.png");

        // Ensure any previous file is removed to avoid confusion.
        if (File.Exists(outputPath))
        {
            File.Delete(outputPath);
        }

        // Create a bitmap of desired size.
        const int width = 800;
        const int height = 600;

        // All disposable objects are wrapped in using statements to guarantee proper cleanup.
        using (var bitmap = new Bitmap(width, height))
        using (var graphics = Graphics.FromImage(bitmap))
        {
            // High quality rendering settings (optional but improves appearance).
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            // 1. Fill the entire background with a solid color.
            using (var backgroundBrush = new SolidBrush(Color.LightSlateGray))
            {
                graphics.FillRectangle(backgroundBrush, 0, 0, width, height);
            }

            // 2. Create a linear gradient brush for the foreground shape.
            // Gradient from semi‑transparent teal to opaque orange.
            var gradientRect = new RectangleF(width * 0.1f, height * 0.1f, width * 0.8f, height * 0.8f);
            using (var gradientBrush = new LinearGradientBrush(
                       gradientRect,
                       Color.FromArgb(180, Color.Teal),
                       Color.FromArgb(255, Color.Orange),
                       LinearGradientMode.ForwardDiagonal))
            {
                // Draw an ellipse using the gradient brush.
                graphics.FillEllipse(gradientBrush, gradientRect);
            }

            // 3. Optionally draw a border around the ellipse using a Pen.
            using (var pen = new Pen(Color.Black, 3))
            {
                graphics.DrawEllipse(pen, gradientRect);
            }

            // Save the bitmap as PNG.
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        // Verify that the file was created and has content.
        try
        {
            var fileInfo = new FileInfo(outputPath);
            if (!fileInfo.Exists)
                throw new FileNotFoundException("The PNG file was not created.", outputPath);

            if (fileInfo.Length == 0)
                throw new InvalidDataException("The PNG file is empty.");

            Console.WriteLine($"Image successfully created: {outputPath}");
            Console.WriteLine($"File size: {fileInfo.Length} bytes");
        }
        catch (Exception ex)
        {
            // Propagate the exception after writing a clear message.
            Console.Error.WriteLine($"Error verifying the output image: {ex.Message}");
            throw;
        }
    }
}
