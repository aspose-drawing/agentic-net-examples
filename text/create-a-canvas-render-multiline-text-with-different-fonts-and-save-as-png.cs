using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const int canvasWidth = 800;
        const int canvasHeight = 300;
        const string outputFileName = "output.png";

        try
        {
            // Create a bitmap canvas
            using (var bitmap = new Bitmap(canvasWidth, canvasHeight))
            // Obtain a Graphics object from the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // High‑quality rendering settings
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                // Fill background with white
                using (var backgroundBrush = new SolidBrush(Color.White))
                {
                    graphics.FillRectangle(backgroundBrush, 0, 0, canvasWidth, canvasHeight);
                }

                // Text lines
                string[] lines = new[]
                {
                    "Hello, World!",
                    "Aspose.Drawing Demo",
                    "Multi‑line Text"
                };

                // Fonts and brushes
                using (var font1 = new Font("Arial", 36, FontStyle.Bold))
                using (var font2 = new Font("Times New Roman", 28, FontStyle.Italic))
                using (var font3 = new Font("Courier New", 24, FontStyle.Regular))
                using (var brush1 = new SolidBrush(Color.DarkBlue))
                using (var brush2 = new SolidBrush(Color.DarkGreen))
                using (var brush3 = new SolidBrush(Color.Maroon))
                {
                    float y = 50f;
                    const float lineSpacing = 10f;

                    // Draw each line with its own style
                    graphics.DrawString(lines[0], font1, brush1, new PointF(20f, y));
                    y += font1.GetHeight(graphics) + lineSpacing;

                    graphics.DrawString(lines[1], font2, brush2, new PointF(20f, y));
                    y += font2.GetHeight(graphics) + lineSpacing;

                    graphics.DrawString(lines[2], font3, brush3, new PointF(20f, y));
                }

                // Save as PNG
                bitmap.Save(outputFileName, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to '{outputFileName}'.");
        }
        catch (Exception ex)
        {
            // Report any errors
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
