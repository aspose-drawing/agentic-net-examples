using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Step 1: Create a source bitmap with some simple graphics.
            const int srcWidth = 200;
            const int srcHeight = 200;
            using (var sourceBitmap = new Bitmap(srcWidth, srcHeight))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background
                    using (var backBrush = new SolidBrush(Color.LightGray))
                    {
                        g.FillRectangle(backBrush, 0, 0, srcWidth, srcHeight);
                    }

                    // Draw a red ellipse
                    using (var pen = new Pen(Color.Red, 3))
                    {
                        g.DrawEllipse(pen, 20, 20, srcWidth - 40, srcHeight - 40);
                    }

                    // Draw blue diagonal lines
                    using (var pen = new Pen(Color.Blue, 2))
                    {
                        g.DrawLine(pen, 0, 0, srcWidth, srcHeight);
                        g.DrawLine(pen, srcWidth, 0, 0, srcHeight);
                    }
                }

                // Save the source image (optional, for verification)
                sourceBitmap.Save("source.png", ImageFormat.Png);

                // Step 2: Create a destination bitmap where transformed drawing will be rendered.
                const int destWidth = 300;
                const int destHeight = 300;
                using (var destBitmap = new Bitmap(destWidth, destHeight))
                {
                    using (var gDest = Graphics.FromImage(destBitmap))
                    {
                        // Clear with white background
                        gDest.Clear(Color.White);

                        // Build a transformation matrix:
                        // 1. Translate by (50, 50)
                        // 2. Rotate by 45 degrees around the origin
                        // 3. Scale by 0.75 in X and 0.5 in Y
                        var transform = new Matrix();
                        transform.Translate(50f, 50f);
                        transform.Rotate(45f);
                        transform.Scale(0.75f, 0.5f);
                        gDest.Transform = transform;

                        // Draw the source bitmap onto the transformed graphics.
                        gDest.DrawImage(sourceBitmap, new Rectangle(0, 0, srcWidth, srcHeight));
                    }

                    // Step 3: Save the transformed result as PNG.
                    const string outputPath = "transformed.png";
                    destBitmap.Save(outputPath, ImageFormat.Png);
                    Console.WriteLine($"Transformed image saved to '{outputPath}'.");
                }
            }
        }
        catch (Exception ex)
        {
            // Report any error – do not swallow silently.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
