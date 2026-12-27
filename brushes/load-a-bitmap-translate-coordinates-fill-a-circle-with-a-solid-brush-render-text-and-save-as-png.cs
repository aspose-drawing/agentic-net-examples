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
        // Define file names (relative to the current directory)
        string sourcePath = Path.Combine(Environment.CurrentDirectory, "source.png");
        string resultPath = Path.Combine(Environment.CurrentDirectory, "result.png");

        // Ensure any previous files are removed to avoid stale data
        if (File.Exists(sourcePath)) File.Delete(sourcePath);
        if (File.Exists(resultPath)) File.Delete(resultPath);

        // Step 1: Create a simple source bitmap and save it locally
        const int srcWidth = 200;
        const int srcHeight = 200;
        using (var sourceBitmap = new Bitmap(srcWidth, srcHeight))
        using (var srcGraphics = Graphics.FromImage(sourceBitmap))
        {
            // Fill background with a light gray color
            srcGraphics.Clear(Color.LightGray);
            // Optionally draw a border to visualize the original image bounds
            using (var pen = new Pen(Color.DarkGray, 2))
            {
                srcGraphics.DrawRectangle(pen, 0, 0, srcWidth - 1, srcHeight - 1);
            }

            // Save the source bitmap as PNG
            sourceBitmap.Save(sourcePath, ImageFormat.Png);
        }

        // Step 2: Load the bitmap, apply transformations, draw shapes and text, then save
        using (var bitmap = new Bitmap(sourcePath))
        using (var graphics = Graphics.FromImage(bitmap))
        {
            // High quality rendering settings
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // Translate coordinate system by (50,50)
            graphics.TranslateTransform(50f, 50f);

            // Fill a circle (ellipse with equal width/height) using a solid brush
            using (var circleBrush = new SolidBrush(Color.FromArgb(255, 0, 120, 215))) // Azure blue
            {
                // The ellipse is defined in the translated coordinate space
                graphics.FillEllipse(circleBrush, 0f, 0f, 100f, 100f);
            }

            // Render text inside the circle
            using (var font = new Font(FontFamily.GenericSansSerif, 16f, FontStyle.Bold, GraphicsUnit.Point))
            using (var textBrush = new SolidBrush(Color.White))
            {
                // Position the text relative to the translated origin
                var text = "Hello Aspose";
                var textSize = graphics.MeasureString(text, font);
                // Center the text within the circle
                float textX = (100f - textSize.Width) / 2f;
                float textY = (100f - textSize.Height) / 2f;
                graphics.DrawString(text, font, textBrush, new PointF(textX, textY));
            }

            // Reset any transformations (optional, not required before saving)
            graphics.ResetTransform();

            // Save the modified bitmap as PNG
            bitmap.Save(resultPath, ImageFormat.Png);
        }

        Console.WriteLine($"Processing complete. Source image: {sourcePath}");
        Console.WriteLine($"Result image: {resultPath}");
    }
}
