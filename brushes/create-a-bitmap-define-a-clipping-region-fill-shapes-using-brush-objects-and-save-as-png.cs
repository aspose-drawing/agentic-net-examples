using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace AsposeDrawingExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                const int width = 400;
                const int height = 300;
                const string outputPath = "clipped_shapes.png";

                // Create a bitmap that will hold the drawing.
                using (var bitmap = new Bitmap(width, height))
                {
                    // Obtain a Graphics object from the bitmap.
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        // Fill the background.
                        graphics.Clear(Color.White);

                        // Define a clipping region – an ellipse inside a rectangle.
                        using (var clipRegion = new Region(new Rectangle(50, 50, 300, 200)))
                        {
                            using (var ellipsePath = new GraphicsPath())
                            {
                                ellipsePath.AddEllipse(50, 50, 300, 200);
                                clipRegion.Intersect(ellipsePath);
                            }

                            // Apply the clipping region to the graphics surface.
                            graphics.Clip = clipRegion;

                            // Fill a semi‑transparent rectangle that exceeds the clip bounds.
                            using (var rectBrush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                            {
                                graphics.FillRectangle(rectBrush, 0, 0, width, height);
                            }

                            // Fill a semi‑transparent ellipse inside the clip.
                            using (var ellipseBrush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                            {
                                graphics.FillEllipse(ellipseBrush, 100, 80, 200, 120);
                            }

                            // Fill a semi‑transparent polygon.
                            using (var polyBrush = new SolidBrush(Color.FromArgb(128, Color.Green)))
                            {
                                Point[] points =
                                {
                                    new Point(200, 30),
                                    new Point(350, 150),
                                    new Point(250, 250),
                                    new Point(150, 250),
                                    new Point(50, 150)
                                };
                                graphics.FillPolygon(polyBrush, points);
                            }
                        }

                        // Draw a black border around the entire image (outside the clip region).
                        using (var pen = new Pen(Color.Black, 2))
                        {
                            graphics.DrawRectangle(pen, 0, 0, width - 1, height - 1);
                        }

                        // Save the bitmap as a PNG file.
                        bitmap.Save(outputPath, ImageFormat.Png);
                        Console.WriteLine($"Image successfully saved to \"{outputPath}\".");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"An error occurred: {ex.Message}");
                Console.Error.WriteLine(ex.StackTrace);
            }
        }
    }
}
