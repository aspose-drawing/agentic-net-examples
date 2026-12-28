using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Use relative paths so the example works anywhere
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "input.png");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

            // -----------------------------------------------------------------
            // 1. Create a simple PNG bitmap that will serve as the input image.
            // -----------------------------------------------------------------
            CreateSampleInputImage(inputPath);

            // -----------------------------------------------------------------
            // 2. Load the PNG bitmap, define a polygon, rotate it locally,
            //    draw it onto the bitmap, and save the result.
            // -----------------------------------------------------------------
            using (Bitmap bitmap = new Bitmap(inputPath))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Define a triangle polygon (three points)
                PointF[] polygonPoints = new PointF[]
                {
                    new PointF(50f, 150f),
                    new PointF(150f, 150f),
                    new PointF(100f, 50f)
                };

                // Build a GraphicsPath from the points
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddPolygon(polygonPoints);

                    // Rotate the path 45 degrees around its centroid
                    PointF centroid = ComputeCentroid(polygonPoints);
                    using (Matrix rotation = new Matrix())
                    {
                        rotation.RotateAt(45f, centroid);
                        path.Transform(rotation);
                    }

                    // Draw the rotated polygon onto the bitmap
                    using (Pen pen = new Pen(Color.Red, 3))
                    {
                        graphics.DrawPath(pen, path);
                    }
                }

                // Save the modified bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // 3. Verify that the output file was created.
            // -----------------------------------------------------------------
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Output image saved successfully: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Failed to save the output image.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }

    // Helper: creates a 200x200 white bitmap with a light‑blue circle.
    private static void CreateSampleInputImage(string path)
    {
        const int width = 200;
        const int height = 200;

        using (Bitmap bmp = new Bitmap(width, height))
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.White);
            using (Brush brush = new SolidBrush(Color.LightBlue))
            {
                g.FillEllipse(brush, 50, 50, 100, 100);
            }

            bmp.Save(path, ImageFormat.Png);
        }
    }

    // Helper: computes the centroid of a set of points.
    private static PointF ComputeCentroid(PointF[] points)
    {
        float sumX = 0f, sumY = 0f;
        foreach (PointF p in points)
        {
            sumX += p.X;
            sumY += p.Y;
        }
        return new PointF(sumX / points.Length, sumY / points.Length);
    }
}
