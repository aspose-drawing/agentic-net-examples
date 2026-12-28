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
        const string outputPath = "transformed_arc.bmp";

        try
        {
            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // ---- Coordinate system transformation ----
                    // Move origin to the center of the bitmap
                    graphics.TranslateTransform(width / 2f, height / 2f);
                    // Rotate the coordinate system by 45 degrees
                    graphics.RotateTransform(45f);

                    // Define a rectangle centered at the transformed origin
                    float rectSize = 200f;
                    var rect = new RectangleF(-rectSize / 2f, -rectSize / 2f, rectSize, rectSize);

                    // ---- Draw an arc ----
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        // Draw an arc from 0 to 270 degrees
                        graphics.DrawArc(pen, rect, 0f, 270f);
                    }

                    // ---- Fill a shape (triangle) ----
                    using (var brush = new SolidBrush(Color.FromArgb(128, Color.Red))) // semi‑transparent red
                    {
                        var points = new PointF[]
                        {
                            new PointF(0, -rectSize / 2f),                     // top vertex
                            new PointF(rectSize / 2f, rectSize / 2f),         // bottom‑right
                            new PointF(-rectSize / 2f, rectSize / 2f)         // bottom‑left
                        };
                        graphics.FillPolygon(brush, points);
                    }
                }

                // Save the bitmap as BMP
                bitmap.Save(outputPath, ImageFormat.Bmp);
                Console.WriteLine($"Image successfully saved to \"{outputPath}\"");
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
