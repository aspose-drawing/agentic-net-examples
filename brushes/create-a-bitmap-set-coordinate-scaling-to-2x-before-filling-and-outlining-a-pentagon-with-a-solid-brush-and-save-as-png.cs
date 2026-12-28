using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        try
        {
            const int width = 200;
            const int height = 200;
            const string outputFile = "pentagon.png";

            // Create a bitmap and obtain a graphics object for drawing.
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Clear background.
                graphics.Clear(Color.White);

                // Apply a 2x scaling transformation.
                graphics.ScaleTransform(2.0f, 2.0f);

                // Define the pentagon vertices (in unscaled coordinates).
                PointF[] pentagon = new PointF[]
                {
                    new PointF(50, 10),   // top vertex
                    new PointF(90, 30),   // top‑right
                    new PointF(80, 70),   // bottom‑right
                    new PointF(20, 70),   // bottom‑left
                    new PointF(10, 30)    // top‑left
                };

                // Fill the pentagon with a solid brush.
                using (var fillBrush = new SolidBrush(Color.CornflowerBlue))
                {
                    graphics.FillPolygon(fillBrush, pentagon);
                }

                // Outline the pentagon with a black pen.
                using (var outlinePen = new Pen(Color.Black, 2))
                {
                    graphics.DrawPolygon(outlinePen, pentagon);
                }

                // Save the result as PNG.
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Pentagon image saved to '{outputFile}'.");
            return 0; // success
        }
        catch (Exception ex)
        {
            // Report the error and exit with error code.
            Console.Error.WriteLine("An error occurred while creating the pentagon image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
