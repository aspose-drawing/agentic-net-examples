using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main(string[] args)
    {
        // Define file names relative to the current directory
        string baseFile = Path.Combine(Environment.CurrentDirectory, "base.png");
        string resultFile = Path.Combine(Environment.CurrentDirectory, "result.png");

        try
        {
            // ------------------------------------------------------------
            // 1. Create a simple source PNG bitmap (200x200, light gray bg)
            // ------------------------------------------------------------
            using (var baseBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(baseBitmap))
                {
                    g.Clear(Color.LightGray);
                }

                // Save the source image
                baseBitmap.Save(baseFile, ImageFormat.Png);
            }

            // ------------------------------------------------------------
            // 2. Load the PNG bitmap we just created
            // ------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(baseFile))
            {
                // ------------------------------------------------------------
                // 3. Prepare to draw on the bitmap
                // ------------------------------------------------------------
                using (var graphics = Graphics.FromImage(sourceBitmap))
                {
                    // High quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    // ------------------------------------------------------------
                    // 4. Rotate the coordinate system 45 degrees around the centre
                    // ------------------------------------------------------------
                    float centerX = sourceBitmap.Width / 2f;
                    float centerY = sourceBitmap.Height / 2f;
                    graphics.TranslateTransform(centerX, centerY);
                    graphics.RotateTransform(45f);
                    graphics.TranslateTransform(-centerX, -centerY);

                    // ------------------------------------------------------------
                    // 5. Define an ellipse area (centered, 120x80)
                    // ------------------------------------------------------------
                    Rectangle ellipseRect = new Rectangle(
                        (int)(centerX - 60), // left
                        (int)(centerY - 40), // top
                        120,                 // width
                        80);                 // height

                    // ------------------------------------------------------------
                    // 6. Create a linear gradient brush for the ellipse
                    // ------------------------------------------------------------
                    using (var gradientBrush = new LinearGradientBrush(
                        ellipseRect,
                        Color.FromArgb(255, 255, 0, 0),   // start: opaque red
                        Color.FromArgb(255, 0, 0, 255),   // end:   opaque blue
                        LinearGradientMode.ForwardDiagonal))
                    {
                        // Optional: add a blend for smoother transition
                        var blend = new Blend
                        {
                            Positions = new[] { 0f, 0.5f, 1f },
                            Factors = new[] { 0f, 0.8f, 0f }
                        };
                        gradientBrush.Blend = blend;

                        // ------------------------------------------------------------
                        // 7. Fill the ellipse with the gradient
                        // ------------------------------------------------------------
                        graphics.FillEllipse(gradientBrush, ellipseRect);
                    }

                    // ------------------------------------------------------------
                    // 8. (Optional) Draw an outline around the ellipse
                    // ------------------------------------------------------------
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawEllipse(pen, ellipseRect);
                    }
                }

                // ------------------------------------------------------------
                // 9. Save the modified bitmap as PNG
                // ------------------------------------------------------------
                sourceBitmap.Save(resultFile, ImageFormat.Png);
            }

            Console.WriteLine($"Processing completed successfully.");
            Console.WriteLine($"Base image:   {baseFile}");
            Console.WriteLine($"Result image: {resultFile}");
            return 0;
        }
        catch (Exception ex)
        {
            // Do not swallow the exception – report it and exit with error code
            Console.Error.WriteLine("An error occurred during image processing:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
