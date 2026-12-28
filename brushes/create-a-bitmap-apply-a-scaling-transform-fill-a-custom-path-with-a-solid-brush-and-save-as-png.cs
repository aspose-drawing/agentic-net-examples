using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Output file path
        string outputPath = Path.Combine(Environment.CurrentDirectory, "scaled_path.png");

        try
        {
            // 1. Create a blank bitmap (200x200, 32bpp ARGB)
            using (Bitmap bitmap = new Bitmap(200, 200, PixelFormat.Format32bppArgb))
            {
                // 2. Obtain a Graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // 3. Apply scaling transform
                    float scaleX = 1.5f;
                    float scaleY = 0.75f;
                    graphics.ScaleTransform(scaleX, scaleY);

                    // 4. Define points for a 5‑point star
                    PointF[] starPoints = new PointF[]
                    {
                        new PointF(50, 10),
                        new PointF(61, 35),
                        new PointF(88, 35),
                        new PointF(66, 50), // corrected typo
                        new PointF(75, 80),
                        new PointF(50, 60),
                        new PointF(25, 80),
                        new PointF(34, 55),
                        new PointF(12, 35),
                        new PointF(39, 35)
                    };

                    // 5. Build and fill the custom path
                    using (GraphicsPath path = new GraphicsPath())
                    {
                        path.AddPolygon(starPoints);

                        using (SolidBrush brush = new SolidBrush(Color.FromArgb(180, 0, 128, 128)))
                        {
                            graphics.FillPath(brush, path);
                        }
                    }

                    // 6. Save the bitmap as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
