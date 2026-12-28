using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Output file name (relative to the current working directory)
        const string outputFile = "output.png";

        // Create a bitmap with a white background
        using (var bitmap = new Bitmap(400, 400))
        {
            // Fill the bitmap with white so the background is visible
            using (var bgGraphics = Graphics.FromImage(bitmap))
            {
                bgGraphics.Clear(Color.White);
            }

            // Create graphics object for drawing
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Draw intersecting lines forming an "X"
                using (var linePen = new Pen(Color.DarkSlateGray, 3))
                {
                    graphics.DrawLine(linePen, 50, 50, 350, 350);
                    graphics.DrawLine(linePen, 350, 50, 50, 350);
                }

                // Define the diamond shape at the intersection
                Point[] diamondPoints = new Point[]
                {
                    new Point(200, 100), // Top
                    new Point(300, 200), // Right
                    new Point(200, 300), // Bottom
                    new Point(100, 200)  // Left
                };

                using (var path = new GraphicsPath())
                {
                    // Add the polygon to the path and close it automatically
                    path.AddPolygon(diamondPoints);

                    // Create a region from the path
                    using (var region = new Region(path))
                    {
                        // Fill the region with a semi‑transparent brush
                        using (var fillBrush = new SolidBrush(Color.FromArgb(128, Color.LightBlue)))
                        {
                            graphics.FillRegion(fillBrush, region);
                        }

                        // Optionally draw the outline of the region
                        using (var outlinePen = new Pen(Color.Blue, 2))
                        {
                            graphics.DrawPath(outlinePen, path);
                        }
                    }
                }

                // Redraw the intersecting lines on top of the fill
                using (var linePen = new Pen(Color.DarkSlateGray, 3))
                {
                    graphics.DrawLine(linePen, 50, 50, 350, 350);
                    graphics.DrawLine(linePen, 350, 50, 50, 350);
                }
            }

            // Save the bitmap as PNG
            bitmap.Save(outputFile, ImageFormat.Png);
            Console.WriteLine($"Image saved successfully to '{outputFile}'.");
        }
    }
}
