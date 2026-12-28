using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        // Define the output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "sample_output.gif");

        // Wrap the whole operation in a try block so that any failure is reported
        try
        {
            // 1. Create a fresh bitmap (400x200) with 32‑bpp ARGB pixel format
            using (var bitmap = new Bitmap(400, 200, PixelFormat.Format32bppArgb))
            {
                // 2. Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Enable high‑quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    // 3. Fill the background with a light color
                    graphics.Clear(Color.LightYellow);

                    // 4. Render some text using a font
                    using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    using (var textBrush = new SolidBrush(Color.Blue))
                    {
                        string text = "Hello Aspose.Drawing!";
                        var textLocation = new PointF(10, 10);
                        graphics.DrawString(text, font, textBrush, textLocation);
                    }

                    // 5. Draw an arc (half ellipse) with a red pen
                    using (var arcPen = new Pen(Color.Red, 3))
                    {
                        var arcRect = new RectangleF(50, 60, 300, 100);
                        float startAngle = 0f;   // degrees clockwise from the x‑axis
                        float sweepAngle = 180f; // draw a half‑ellipse
                        graphics.DrawArc(arcPen, arcRect, startAngle, sweepAngle);
                    }
                }

                // 6. Save the bitmap as a GIF image
                bitmap.Save(outputPath, ImageFormat.Gif);
            }

            Console.WriteLine($"Image successfully created and saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report the error and rethrow to avoid silent failure
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            throw;
        }
    }
}
