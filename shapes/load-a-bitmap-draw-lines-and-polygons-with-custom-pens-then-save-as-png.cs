using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths relative to the current directory
            string sourcePath = Path.Combine(Directory.GetCurrentDirectory(), "source.bmp");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

            // -----------------------------------------------------------------
            // Step 1: Create a simple source bitmap and save it locally.
            // -----------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200, PixelFormat.Format32bppArgb))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background with a light gray color
                    g.Clear(Color.LightGray);
                }

                // Save the bitmap as BMP (any format works for the load step)
                sourceBitmap.Save(sourcePath, ImageFormat.Bmp);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the bitmap, draw lines and polygons with custom pens.
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(sourcePath))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Enable high quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // ----- Draw custom lines -----
                    using (var redPen = new Pen(Color.Red, 3))
                    {
                        redPen.DashStyle = DashStyle.Dash;
                        graphics.DrawLine(redPen, new Point(10, 10), new Point(190, 10));
                        graphics.DrawLine(redPen, new Point(190, 10), new Point(190, 190));
                        graphics.DrawLine(redPen, new Point(190, 190), new Point(10, 190));
                        graphics.DrawLine(redPen, new Point(10, 190), new Point(10, 10));
                    }

                    // ----- Draw and fill a polygon -----
                    Point[] polygonPoints = new Point[]
                    {
                        new Point(50, 150),
                        new Point(150, 150),
                        new Point(100, 50)
                    };

                    // Fill the polygon with a semi‑transparent green brush
                    using (var greenBrush = new SolidBrush(Color.FromArgb(128, Color.Green)))
                    {
                        graphics.FillPolygon(greenBrush, polygonPoints);
                    }

                    // Outline the polygon with a solid blue pen
                    using (var bluePen = new Pen(Color.Blue, 2))
                    {
                        graphics.DrawPolygon(bluePen, polygonPoints);
                    }

                    // -----------------------------------------------------------------
                    // Step 3: Save the modified image as PNG.
                    // -----------------------------------------------------------------
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image processing completed successfully.");
            Console.WriteLine($"Source bitmap: {sourcePath}");
            Console.WriteLine($"Output PNG   : {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred during image processing:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
