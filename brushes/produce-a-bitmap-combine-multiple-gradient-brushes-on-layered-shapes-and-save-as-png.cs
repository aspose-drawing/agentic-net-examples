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
        string outputPath = Path.Combine(Environment.CurrentDirectory, "gradient_output.png");

        const int width = 800;
        const int height = 600;

        try
        {
            // Create bitmap canvas
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Obtain graphics object
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering settings
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    // 1. Fill background
                    using (SolidBrush backgroundBrush = new SolidBrush(Color.FromArgb(30, 30, 30)))
                    {
                        graphics.FillRectangle(backgroundBrush, new Rectangle(0, 0, width, height));
                    }

                    // 2. Rectangle with vertical linear gradient
                    Rectangle rect1 = new Rectangle(50, 50, 300, 200);
                    using (LinearGradientBrush linearBrush = new LinearGradientBrush(
                        rect1,
                        Color.FromArgb(70, 130, 180),   // SteelBlue
                        Color.FromArgb(135, 206, 250), // LightSkyBlue
                        LinearGradientMode.Vertical))
                    {
                        graphics.FillRectangle(linearBrush, rect1);
                    }

                    // 3. Triangle with path gradient
                    Point[] trianglePoints = new Point[]
                    {
                        new Point(500, 100),
                        new Point(650, 300),
                        new Point(350, 300)
                    };

                    using (PathGradientBrush pathBrush = new PathGradientBrush(trianglePoints))
                    {
                        pathBrush.CenterColor = Color.FromArgb(255, 255, 255, 200); // Semi‑transparent white
                        pathBrush.SurroundColors = new Color[]
                        {
                            Color.FromArgb(255, 255, 140, 0), // Orange
                            Color.FromArgb(255, 255, 69, 0),  // RedOrange
                            Color.FromArgb(255, 255, 215, 0) // Gold
                        };
                        pathBrush.SetSigmaBellShape(0.5f, 1.0f);
                        graphics.FillPolygon(pathBrush, trianglePoints);
                    }

                    // 4. Ellipse with diagonal linear gradient
                    Rectangle ellipseRect = new Rectangle(200, 350, 400, 200);
                    using (LinearGradientBrush ellipseBrush = new LinearGradientBrush(
                        ellipseRect,
                        Color.FromArgb(255, 123, 104, 238), // MediumSlateBlue
                        Color.FromArgb(255, 72, 61, 139),   // DarkSlateBlue
                        LinearGradientMode.ForwardDiagonal))
                    {
                        graphics.FillEllipse(ellipseBrush, ellipseRect);
                    }

                    // 5. Draw outlines
                    using (Pen outlinePen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawRectangle(outlinePen, rect1);
                        graphics.DrawPolygon(outlinePen, trianglePoints);
                        graphics.DrawEllipse(outlinePen, ellipseRect);
                    }
                }

                // Save as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the gradient image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
