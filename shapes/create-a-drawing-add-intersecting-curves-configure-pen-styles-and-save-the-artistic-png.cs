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
            // Define output file path (relative to the current directory)
            string outputFile = Path.Combine(Environment.CurrentDirectory, "intersecting_curves.png");

            // Create a bitmap to draw on
            using (Bitmap bitmap = new Bitmap(800, 600))
            {
                // Obtain a Graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // High quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Configure a blue pen with custom dash style and rounded joins
                    using (Pen bluePen = new Pen(Color.Blue, 3))
                    {
                        bluePen.DashStyle = DashStyle.DashDot;
                        bluePen.LineJoin = LineJoin.Round;
                        bluePen.StartCap = LineCap.Round;
                        bluePen.EndCap = LineCap.Round;

                        // Create a path that will hold two intersecting curves
                        using (GraphicsPath path = new GraphicsPath())
                        {
                            // First curve – a gentle S shape
                            PointF[] curve1 = new PointF[]
                            {
                                new PointF(100, 500),
                                new PointF(200, 100),
                                new PointF(300, 500),
                                new PointF(400, 100)
                            };
                            path.AddCurve(curve1);

                            // Second curve – a zig‑zag that crosses the first one
                            PointF[] curve2 = new PointF[]
                            {
                                new PointF(100, 100),
                                new PointF(200, 500),
                                new PointF(300, 100),
                                new PointF(400, 500)
                            };
                            path.AddCurve(curve2);

                            // Draw the intersecting curves
                            graphics.DrawPath(bluePen, path);
                        }
                    }

                    // Optionally, add a semi‑transparent fill to highlight the intersection area
                    using (Brush fillBrush = new SolidBrush(Color.FromArgb(60, Color.LightCoral)))
                    {
                        // Create a closed path that approximates the overlapping region
                        using (GraphicsPath fillPath = new GraphicsPath())
                        {
                            // Re‑use the same points to form a polygon (for demonstration)
                            PointF[] polygon = new PointF[]
                            {
                                new PointF(200, 300),
                                new PointF(250, 200),
                                new PointF(300, 300),
                                new PointF(250, 400)
                            };
                            fillPath.AddPolygon(polygon);
                            graphics.FillPath(fillBrush, fillPath);
                        }
                    }
                }

                // Save the bitmap as PNG using System.Drawing.Imaging.ImageFormat
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created successfully
            if (File.Exists(outputFile))
            {
                FileInfo info = new FileInfo(outputFile);
                Console.WriteLine($"Image saved successfully: {outputFile}");
                Console.WriteLine($"File size: {info.Length} bytes");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output image file.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
