using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file paths in the current directory
        string baseDir = Directory.GetCurrentDirectory();
        string inputPath = Path.Combine(baseDir, "sample_input.png");
        string outputPath = Path.Combine(baseDir, "sample_output.png");

        // Step 1: Create a simple PNG image (white background)
        const int width = 400;
        const int height = 300;
        using (var bitmap = new Bitmap(width, height))
        {
            using (var g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.White);
            }
            bitmap.Save(inputPath, ImageFormat.Png);
        }

        // Verify input file creation
        if (!File.Exists(inputPath))
            throw new FileNotFoundException("Failed to create the input PNG image.", inputPath);

        // Step 2: Load the PNG, draw a thick magenta arc, and save it
        using (var sourceBitmap = new Bitmap(inputPath))
        {
            using (var graphics = Graphics.FromImage(sourceBitmap))
            {
                using (var pen = new Pen(Color.Magenta, 10)) // 10‑pixel thick pen
                {
                    float margin = 20f;
                    var rect = new RectangleF(
                        margin,
                        margin,
                        sourceBitmap.Width - 2 * margin,
                        sourceBitmap.Height - 2 * margin);

                    // Draw arc: start at 0°, sweep 270° clockwise
                    graphics.DrawArc(pen, rect, 0f, 270f);
                }
            }
            sourceBitmap.Save(outputPath, ImageFormat.Png);
        }

        // Verify output file creation
        if (File.Exists(outputPath) && new FileInfo(outputPath).Length > 0)
        {
            Console.WriteLine($"Arc drawn successfully. Output saved to: {outputPath}");
        }
        else
        {
            throw new InvalidOperationException("The output PNG was not created or is empty.");
        }
    }
}
