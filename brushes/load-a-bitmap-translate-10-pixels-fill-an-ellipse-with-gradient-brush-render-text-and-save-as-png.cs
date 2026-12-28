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
        // Define file names in the current directory
        string inputFile = Path.Combine(Directory.GetCurrentDirectory(), "sample_input.png");
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "sample_output.png");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple source bitmap and save it as PNG.
            // ------------------------------------------------------------
            const int srcWidth = 200;
            const int srcHeight = 200;

            using (var srcBitmap = new Bitmap(srcWidth, srcHeight))
            using (var srcGraphics = Graphics.FromImage(srcBitmap))
            {
                // Fill background with light gray
                srcGraphics.Clear(Color.LightGray);

                // Draw a simple rectangle for visual reference
                using (var pen = new Pen(Color.DarkGray, 2))
                {
                    srcGraphics.DrawRectangle(pen, 20, 20, srcWidth - 40, srcHeight - 40);
                }

                // Save the source bitmap
                srcBitmap.Save(inputFile, ImageFormat.Png);
                Console.WriteLine($"Created source image: {inputFile}");
            }

            // ------------------------------------------------------------
            // Step 2: Load the bitmap, apply translation, draw ellipse with
            //         gradient brush, render text, and save as PNG.
            // ------------------------------------------------------------
            using (var bitmap = new Bitmap(inputFile))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Apply a translation of 10 pixels right and down
                graphics.TranslateTransform(10f, 10f);

                // Define an ellipse bounding rectangle
                float ellipseX = 30f;
                float ellipseY = 30f;
                float ellipseWidth = 120f;
                float ellipseHeight = 80f;
                var ellipseRect = new RectangleF(ellipseX, ellipseY, ellipseWidth, ellipseHeight);

                // Create a linear gradient brush from blue to cyan
                using (var gradientBrush = new LinearGradientBrush(
                    ellipseRect,
                    Color.Blue,
                    Color.Cyan,
                    LinearGradientMode.ForwardDiagonal))
                {
                    // Fill the ellipse
                    graphics.FillEllipse(gradientBrush, ellipseRect);
                }

                // Set high‑quality text rendering
                graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                // Prepare text drawing
                string text = "Aspose.Drawing Demo";
                using (var font = new Font("Arial", 16, FontStyle.Bold))
                using (var textBrush = new SolidBrush(Color.White))
                {
                    // Measure text to center it inside the ellipse
                    var textSize = graphics.MeasureString(text, font);
                    float textX = ellipseX + (ellipseWidth - textSize.Width) / 2f;
                    float textY = ellipseY + (ellipseHeight - textSize.Height) / 2f;

                    graphics.DrawString(text, font, textBrush, textX, textY);
                }

                // Save the modified bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Processed image saved as: {outputFile}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
