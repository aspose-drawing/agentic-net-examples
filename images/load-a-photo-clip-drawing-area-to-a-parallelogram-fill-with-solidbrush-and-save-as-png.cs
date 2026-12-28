using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output folder
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // Paths for the temporary input image and the final result
            string inputPath = Path.Combine(outputDir, "input.png");
            string resultPath = Path.Combine(outputDir, "clipped.png");

            // -----------------------------------------------------------------
            // 1. Create a sample image that will act as the "photo" to load.
            // -----------------------------------------------------------------
            using (Bitmap sample = new Bitmap(200, 200))
            {
                using (Graphics g = Graphics.FromImage(sample))
                {
                    // Light gray background
                    g.Clear(Color.LightGray);

                    // Draw a red ellipse for visual reference
                    using (Pen pen = new Pen(Color.Red, 3))
                    {
                        g.DrawEllipse(pen, 20, 20, 160, 160);
                    }
                }

                // Save the sample image locally
                sample.Save(inputPath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // 2. Load the image, clip to a parallelogram, fill with a brush.
            // -----------------------------------------------------------------
            using (Bitmap bitmap = new Bitmap(inputPath))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    // Define the four corners of the parallelogram
                    PointF[] parallelogram = new PointF[]
                    {
                        new PointF(30, 30),   // top‑left
                        new PointF(170, 20),  // top‑right (slightly shifted down)
                        new PointF(160, 170), // bottom‑right
                        new PointF(20, 180)   // bottom‑left (slightly shifted right)
                    };

                    // Build a path from the points
                    using (GraphicsPath clipPath = new GraphicsPath())
                    {
                        clipPath.AddPolygon(parallelogram);
                        // Apply the clipping region
                        g.SetClip(clipPath, CombineMode.Replace);
                    }

                    // Fill the clipped region with a semi‑transparent blue brush
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                    {
                        g.FillRectangle(brush, 0, 0, bitmap.Width, bitmap.Height);
                    }
                }

                // Save the modified image as PNG
                bitmap.Save(resultPath, ImageFormat.Png);
            }

            Console.WriteLine($"Processing complete. Result saved to: {resultPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
