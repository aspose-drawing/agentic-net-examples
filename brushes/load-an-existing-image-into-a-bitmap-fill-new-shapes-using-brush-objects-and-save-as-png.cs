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
        try
        {
            // Prepare a temporary folder for the demo files
            string demoFolder = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
            Directory.CreateDirectory(demoFolder);

            // -----------------------------------------------------------------
            // Step 1: Create a simple base image and save it as PNG
            // -----------------------------------------------------------------
            string baseImagePath = Path.Combine(demoFolder, "base.png");
            const int width = 400;
            const int height = 300;

            using (var baseBitmap = new Bitmap(width, height))
            {
                using (Graphics g = Graphics.FromImage(baseBitmap))
                {
                    // Fill background
                    g.Clear(Color.LightGray);

                    // Draw a label so we can see the original content later
                    using (Font font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Pixel))
                    {
                        g.DrawString("Base Image", font, Brushes.Black, new PointF(10, 10));
                    }
                }

                // Save the base image
                baseBitmap.Save(baseImagePath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the existing image, draw new shapes with brushes, and save
            // -----------------------------------------------------------------
            string finalImagePath = Path.Combine(demoFolder, "final.png");

            using (var loadedBitmap = new Bitmap(baseImagePath))
            {
                using (Graphics g = Graphics.FromImage(loadedBitmap))
                {
                    // 1) Semi‑transparent red rectangle
                    using (Brush rectBrush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                    {
                        g.FillRectangle(rectBrush, new Rectangle(50, 50, 100, 80));
                    }

                    // 2) Semi‑transparent blue ellipse
                    using (Brush ellipseBrush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                    {
                        g.FillEllipse(ellipseBrush, new Rectangle(200, 50, 120, 80));
                    }

                    // 3) Semi‑transparent green polygon
                    using (Brush polyBrush = new SolidBrush(Color.FromArgb(128, Color.Green)))
                    {
                        Point[] polygonPoints =
                        {
                            new Point(150, 200),
                            new Point(250, 150),
                            new Point(350, 200),
                            new Point(300, 250),
                            new Point(200, 250)
                        };
                        g.FillPolygon(polyBrush, polygonPoints);
                    }
                }

                // Save the modified image
                loadedBitmap.Save(finalImagePath, ImageFormat.Png);
            }

            Console.WriteLine($"Base image created at: {baseImagePath}");
            Console.WriteLine($"Final image with shapes saved at: {finalImagePath}");
        }
        catch (Exception ex)
        {
            // Report any unexpected errors – do not swallow them
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
