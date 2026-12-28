using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 400;
        const string outputPath = "gradient_region.png";

        try
        {
            // Create a bitmap that will hold the drawing
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background
                    graphics.Clear(Color.White);

                    // Build a complex shape (star + ellipse) using a GraphicsPath
                    using (var path = new GraphicsPath())
                    {
                        PointF[] starPoints = new PointF[]
                        {
                            new PointF(200, 50),
                            new PointF(217, 150),
                            new PointF(300, 150),
                            new PointF(233, 200),
                            new PointF(250, 300),
                            new PointF(200, 240),
                            new PointF(150, 300),
                            new PointF(167, 200),
                            new PointF(100, 150),
                            new PointF(183, 150)
                        };
                        path.AddPolygon(starPoints);
                        path.AddEllipse(100, 100, 200, 200);

                        // Create a region from the path and set it as the clipping region
                        using (var region = new Region(path))
                        {
                            graphics.SetClip(region, CombineMode.Replace);

                            // Use a PathGradientBrush to fill the region with a radial gradient
                            using (var brush = new PathGradientBrush(path))
                            {
                                brush.CenterColor = Color.FromArgb(255, 255, 0, 0); // Red center
                                brush.SurroundColors = new Color[] { Color.Blue };
                                brush.CenterPoint = new PointF(width / 2f, height / 2f);

                                // Fill the clipped area
                                graphics.FillRectangle(brush, 0, 0, width, height);
                            }

                            // Reset clipping so we can draw the outline
                            graphics.ResetClip();
                        }

                        // Optional: draw the outline of the complex shape
                        using (var pen = new Pen(Color.Black, 2))
                        {
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
