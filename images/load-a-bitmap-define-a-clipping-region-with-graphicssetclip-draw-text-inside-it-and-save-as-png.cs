using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        // Define file names relative to the current working directory
        string inputPath = Path.Combine(Environment.CurrentDirectory, "input.bmp");
        string outputPath = Path.Combine(Environment.CurrentDirectory, "clipped_text.png");

        // Step 1: Create a simple source bitmap and save it locally
        CreateSourceBitmap(inputPath);

        // Step 2: Load the bitmap, apply a clipping region, draw text, and save as PNG
        ApplyClippingAndDrawText(inputPath, outputPath);

        Console.WriteLine($"Processing complete. Output saved to: {outputPath}");
    }

    private static void CreateSourceBitmap(string filePath)
    {
        const int width = 400;
        const int height = 200;

        using (var bitmap = new Bitmap(width, height))
        using (var graphics = Graphics.FromImage(bitmap))
        {
            // Fill background
            graphics.Clear(Color.LightGray);

            // Optional: draw a border around the whole image for reference
            using (var borderPen = new Pen(Color.DarkGray, 2))
            {
                graphics.DrawRectangle(borderPen, 0, 0, width - 1, height - 1);
            }

            // Save as BMP (any format works; we will load it later)
            bitmap.Save(filePath, ImageFormat.Bmp);
        }

        Console.WriteLine($"Source bitmap created at: {filePath}");
    }

    private static void ApplyClippingAndDrawText(string inputPath, string outputPath)
    {
        // Load the bitmap from the file we just created
        using (var bitmap = new Bitmap(inputPath))
        using (var graphics = Graphics.FromImage(bitmap))
        {
            // Define the clipping rectangle (position and size)
            var clipRect = new Rectangle(50, 50, 300, 100);

            // Apply the clipping region
            graphics.SetClip(clipRect, CombineMode.Replace);

            // Prepare drawing resources
            using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var brush = new SolidBrush(Color.Blue))
            {
                // Draw text that extends beyond the clipping rectangle.
                // Only the portion inside the clipRect will be rendered.
                string text = "Clipped Text Example";
                var textLocation = new PointF(0, 70); // Starts left of the clip region
                graphics.DrawString(text, font, brush, textLocation);
            }

            // Reset clipping to draw the visual outline of the clipping rectangle
            graphics.ResetClip();
            using (var pen = new Pen(Color.Red, 2))
            {
                graphics.DrawRectangle(pen, clipRect);
            }

            // Save the modified bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Clipped image saved at: {outputPath}");
    }
}
