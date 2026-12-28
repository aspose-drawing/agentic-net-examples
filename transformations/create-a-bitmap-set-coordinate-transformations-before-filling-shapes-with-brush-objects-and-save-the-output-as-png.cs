using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "transformed_shapes.png");

        // Ensure any previous file is removed to avoid confusion
        if (File.Exists(outputPath))
        {
            File.Delete(outputPath);
        }

        // Create a bitmap to draw on
        const int width = 400;
        const int height = 400;
        using (Bitmap bitmap = new Bitmap(width, height))
        {
            // Obtain a Graphics object from the bitmap
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                // High quality rendering
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.Clear(Color.White);

                // -------------------------------------------------
                // 1. Apply a series of coordinate transformations
                // -------------------------------------------------
                // Move the origin to the centre of the bitmap
                g.TranslateTransform(width / 2f, height / 2f);
                // Rotate 45 degrees around the new origin
                g.RotateTransform(45f);
                // Scale non‑uniformly (stretch X, shrink Y)
                g.ScaleTransform(1.5f, 0.75f);

                // -------------------------------------------------
                // 2. Fill a rectangle with a solid brush
                // -------------------------------------------------
                using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(180, Color.CornflowerBlue)))
                {
                    // Rectangle centred at the transformed origin
                    Rectangle rect = new Rectangle(-100, -50, 200, 100);
                    g.FillRectangle(solidBrush, rect);
                }

                // -------------------------------------------------
                // 3. Fill an ellipse with a linear gradient brush
                // -------------------------------------------------
                Rectangle ellipseBounds = new Rectangle(-80, -80, 160, 160);
                using (LinearGradientBrush linGradBrush = new LinearGradientBrush(
                    ellipseBounds,
                    Color.Red,
                    Color.Yellow,
                    LinearGradientMode.ForwardDiagonal))
                {
                    g.FillEllipse(linGradBrush, ellipseBounds);
                }

                // -------------------------------------------------
                // 4. Fill a triangle with a path gradient brush
                // -------------------------------------------------
                Point[] trianglePoints = new Point[]
                {
                    new Point(0, -120),
                    new Point(104, 60),
                    new Point(-104, 60)
                };
                using (PathGradientBrush pathGradBrush = new PathGradientBrush(trianglePoints))
                {
                    // Center colour (bright)
                    pathGradBrush.CenterColor = Color.FromArgb(200, Color.Lime);
                    // Colours at the triangle vertices
                    pathGradBrush.SurroundColors = new Color[]
                    {
                        Color.FromArgb(200, Color.DarkGreen),
                        Color.FromArgb(200, Color.DarkGreen),
                        Color.FromArgb(200, Color.DarkGreen)
                    };
                    g.FillPolygon(pathGradBrush, trianglePoints);
                }

                // -------------------------------------------------
                // 5. Reset transformation to draw a border in original space
                // -------------------------------------------------
                g.ResetTransform();
                using (Pen borderPen = new Pen(Color.Black, 2))
                {
                    g.DrawRectangle(borderPen, 0, 0, width - 1, height - 1);
                }
            }

            // Save the bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        // Verify that the file was created successfully
        if (File.Exists(outputPath))
        {
            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        else
        {
            Console.Error.WriteLine("Failed to save the image.");
            Environment.Exit(1);
        }
    }
}
