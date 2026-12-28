using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in the current directory
        string sourcePath = Path.Combine(Environment.CurrentDirectory, "source.png");
        string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple source bitmap and save it locally.
            // ------------------------------------------------------------
            const int srcWidth = 400;
            const int srcHeight = 300;

            using (var sourceBitmap = new Bitmap(srcWidth, srcHeight, PixelFormat.Format32bppArgb))
            using (var gSrc = Graphics.FromImage(sourceBitmap))
            {
                // Fill the whole bitmap with a light gray background
                gSrc.Clear(Color.LightGray);

                // Draw a thin border so we can see the original image bounds
                using (var borderPen = new Pen(Color.DarkGray, 1))
                {
                    gSrc.DrawRectangle(borderPen, 0, 0, srcWidth - 1, srcHeight - 1);
                }

                // Save the source image – this is the "input" we will later load.
                sourceBitmap.Save(sourcePath, ImageFormat.Png);
            }

            // ------------------------------------------------------------
            // Step 2: Load the bitmap we just created.
            // ------------------------------------------------------------
            using (var loadedImage = Image.FromFile(sourcePath))
            {
                // Ensure the loaded image is a Bitmap so we can draw onto it.
                if (loadedImage is not Bitmap bitmap)
                {
                    Console.Error.WriteLine("Loaded image is not a bitmap.");
                    return;
                }

                // ------------------------------------------------------------
                // Step 3: Fill a region and draw a cardinal spline.
                // ------------------------------------------------------------
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Define a rectangular region (you could also use a complex path).
                    var regionRect = new RectangleF(50, 50, 300, 200);
                    using (var region = new Region(regionRect))
                    {
                        // Fill the region with a semi‑transparent blue brush.
                        using (var fillBrush = new SolidBrush(Color.FromArgb(128, 70, 130, 180))) // SteelBlue with 50% opacity
                        {
                            graphics.FillRegion(fillBrush, region);
                        }
                    }

                    // Define points for a cardinal spline (curve) that lies inside the region.
                    PointF[] splinePoints = new PointF[]
                    {
                        new PointF(70, 240),
                        new PointF(130, 120),
                        new PointF(200, 180),
                        new PointF(270, 100),
                        new PointF(340, 220)
                    };

                    // Draw the spline with a visible pen.
                    using (var curvePen = new Pen(Color.DarkBlue, 3))
                    {
                        // Tension of 0.5 gives a smooth curve; you can experiment with other values.
                        graphics.DrawCurve(curvePen, splinePoints, 0.5f);
                    }
                }

                // ------------------------------------------------------------
                // Step 4: Save the modified bitmap as PNG.
                // ------------------------------------------------------------
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image processed successfully. Output saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors – do not swallow them.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
