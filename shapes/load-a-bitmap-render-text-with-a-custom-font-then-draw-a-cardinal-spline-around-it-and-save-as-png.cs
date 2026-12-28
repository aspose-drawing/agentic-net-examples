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
        // Define relative file names
        string sourceFile = Path.Combine(Directory.GetCurrentDirectory(), "source.bmp");
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        try
        {
            // -------------------------------------------------
            // Step 1: Create a simple source bitmap and save it
            // -------------------------------------------------
            const int srcWidth = 400;
            const int srcHeight = 200;

            using (var sourceBitmap = new Bitmap(srcWidth, srcHeight, PixelFormat.Format32bppArgb))
            using (var gSrc = Graphics.FromImage(sourceBitmap))
            {
                gSrc.Clear(Color.LightGray);
                // Optionally draw a border to visualize the source image
                using (var borderPen = new Pen(Color.DarkGray, 2))
                {
                    gSrc.DrawRectangle(borderPen, 0, 0, srcWidth - 1, srcHeight - 1);
                }

                sourceBitmap.Save(sourceFile, ImageFormat.Bmp);
                Console.WriteLine($"Source bitmap created at: {sourceFile}");
            }

            // -------------------------------------------------
            // Step 2: Load the bitmap, render text, draw spline
            // -------------------------------------------------
            using (var bitmap = new Bitmap(sourceFile))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // High‑quality rendering
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                // Text to render
                const string text = "Hello Aspose.Drawing!";
                // Custom font – using a common font family; replace with any installed font
                using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                using (var textBrush = new SolidBrush(Color.DarkBlue))
                {
                    // Measure text to obtain its bounding rectangle
                    SizeF textSize = graphics.MeasureString(text, font);
                    PointF textLocation = new PointF(20, 20);
                    graphics.DrawString(text, font, textBrush, textLocation);

                    // -------------------------------------------------
                    // Step 3: Build points for a cardinal spline around the text
                    // -------------------------------------------------
                    // Create a rectangle slightly larger than the text bounds
                    RectangleF textRect = new RectangleF(
                        textLocation.X - 10,
                        textLocation.Y - 10,
                        textSize.Width + 20,
                        textSize.Height + 20);

                    // Define points (clockwise) around the rectangle
                    PointF[] splinePoints = new PointF[]
                    {
                        new PointF(textRect.Left,  textRect.Top),               // Top‑left
                        new PointF(textRect.Right, textRect.Top),               // Top‑right
                        new PointF(textRect.Right, textRect.Bottom),            // Bottom‑right
                        new PointF(textRect.Left,  textRect.Bottom),            // Bottom‑left
                        new PointF(textRect.Left,  textRect.Top)                // Close the loop
                    };

                    // Draw the cardinal spline (curve) with a moderate tension
                    using (var curvePen = new Pen(Color.Red, 2))
                    {
                        const float tension = 0.5f; // 0 = tight, 1 = loose
                        graphics.DrawCurve(curvePen, splinePoints, tension);
                    }
                }

                // -------------------------------------------------
                // Step 4: Save the final image as PNG
                // -------------------------------------------------
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Result image saved as PNG at: {outputFile}");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow; report the error
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
