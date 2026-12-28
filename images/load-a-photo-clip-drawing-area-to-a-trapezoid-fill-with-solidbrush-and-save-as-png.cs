using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in the current directory (no absolute paths)
        string sourcePath = Path.Combine(Directory.GetCurrentDirectory(), "source.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        try
        {
            // ------------------------------------------------------------
            // 1. Create a simple source image if it does not already exist
            // ------------------------------------------------------------
            if (!File.Exists(sourcePath))
            {
                using (Bitmap sourceBmp = new Bitmap(200, 200))
                {
                    using (Graphics g = Graphics.FromImage(sourceBmp))
                    {
                        // Light background
                        g.Clear(Color.LightGray);

                        // Draw a red ellipse for visual reference
                        using (Pen pen = new Pen(Color.Red, 3))
                        {
                            g.DrawEllipse(pen, 20, 20, 160, 160);
                        }
                    }

                    // Save as PNG
                    sourceBmp.Save(sourcePath, ImageFormat.Png);
                }

                Console.WriteLine($"Created sample source image at: {sourcePath}");
            }

            // ------------------------------------------------------------
            // 2. Load the source image
            // ------------------------------------------------------------
            using (Bitmap sourceImage = new Bitmap(sourcePath))
            {
                // ------------------------------------------------------------
                // 3. Prepare an output bitmap (same size as source)
                // ------------------------------------------------------------
                using (Bitmap outputBitmap = new Bitmap(sourceImage.Width, sourceImage.Height))
                {
                    using (Graphics graphics = Graphics.FromImage(outputBitmap))
                    {
                        // Optional: copy the original image onto the output canvas
                        graphics.DrawImage(sourceImage, 0, 0, sourceImage.Width, sourceImage.Height);

                        // ------------------------------------------------------------
                        // 4. Define a trapezoid clipping region
                        // ------------------------------------------------------------
                        Point[] trapezoidPoints = new Point[]
                        {
                            new Point(50, 0),               // top‑left
                            new Point(150, 0),              // top‑right
                            new Point(180, sourceImage.Height), // bottom‑right
                            new Point(20, sourceImage.Height)   // bottom‑left
                        };

                        using (GraphicsPath clipPath = new GraphicsPath())
                        {
                            clipPath.AddPolygon(trapezoidPoints);

                            // Apply the clipping region
                            graphics.SetClip(clipPath, CombineMode.Replace);

                            // ------------------------------------------------------------
                            // 5. Fill the clipped area with a solid brush
                            // ------------------------------------------------------------
                            using (SolidBrush brush = new SolidBrush(Color.FromArgb(128, Color.Blue))) // semi‑transparent blue
                            {
                                graphics.FillRectangle(brush, 0, 0, outputBitmap.Width, outputBitmap.Height);
                            }

                            // Reset clipping if further drawing is needed (not required here)
                            graphics.ResetClip();
                        }
                    }

                    // ------------------------------------------------------------
                    // 6. Save the result as PNG
                    // ------------------------------------------------------------
                    outputBitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Trapezoid‑clipped image saved successfully at: {outputPath}");
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report and exit with error code
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
