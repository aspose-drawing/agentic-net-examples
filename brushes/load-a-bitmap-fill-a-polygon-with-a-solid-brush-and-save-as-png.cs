using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        try
        {
            // Prepare temporary working directory
            string workDir = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
            Directory.CreateDirectory(workDir);

            // Paths for the source bitmap and the final PNG
            string sourcePath = Path.Combine(workDir, "source.bmp");
            string outputPath = Path.Combine(workDir, "filledPolygon.png");

            // -----------------------------------------------------------------
            // Step 1: Create a simple source bitmap and save it to disk.
            // -----------------------------------------------------------------
            using (var sourceBmp = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBmp))
                {
                    // Fill background with a light colour
                    g.Clear(Color.LightGray);
                }

                // Save as BMP (any format works for the load step)
                sourceBmp.Save(sourcePath, ImageFormat.Bmp);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the bitmap, fill a polygon, and save as PNG.
            // -----------------------------------------------------------------
            using (var loadedBmp = new Bitmap(sourcePath))
            {
                using (var g = Graphics.FromImage(loadedBmp))
                {
                    // Define a triangle polygon
                    Point[] polygonPoints = new Point[]
                    {
                        new Point(50, 150),
                        new Point(150, 150),
                        new Point(100, 50)
                    };

                    // Fill the polygon with a semi‑transparent blue brush
                    using (var fillBrush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                    {
                        g.FillPolygon(fillBrush, polygonPoints);
                    }

                    // Optional: draw the polygon outline
                    using (var outlinePen = new Pen(Color.Black, 2))
                    {
                        g.DrawPolygon(outlinePen, polygonPoints);
                    }
                }

                // Save the modified image as PNG
                loadedBmp.Save(outputPath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // Step 3: Verify the output file.
            // -----------------------------------------------------------------
            if (File.Exists(outputPath))
            {
                long fileSize = new FileInfo(outputPath).Length;
                Console.WriteLine($"Polygon filled image saved successfully: {outputPath}");
                Console.WriteLine($"File size: {fileSize} bytes");
                return 0; // success
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
                return 1;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
