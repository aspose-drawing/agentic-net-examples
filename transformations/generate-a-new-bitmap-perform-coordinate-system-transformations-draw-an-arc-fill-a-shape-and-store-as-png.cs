using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define the output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "transformed_arc.png");

        try
        {
            // Create a bitmap with a 32‑bit ARGB pixel format
            using (Bitmap bitmap = new Bitmap(400, 300, PixelFormat.Format32bppArgb))
            {
                // Obtain a Graphics object for drawing on the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Clear the background to white
                    graphics.Clear(Color.White);

                    // ----- Coordinate system transformations -----
                    // Move the origin to the centre of the bitmap
                    graphics.TranslateTransform(bitmap.Width / 2f, bitmap.Height / 2f);
                    // Rotate the coordinate system by 45 degrees
                    graphics.RotateTransform(45f);
                    // Scale the Y axis to 0.5 (compress vertically)
                    graphics.ScaleTransform(1f, 0.5f);

                    // ----- Draw an arc -----
                    using (Pen arcPen = new Pen(Color.Blue, 3))
                    {
                        // Bounding rectangle for the ellipse that defines the arc
                        RectangleF arcBounds = new RectangleF(-100, -50, 200, 100);
                        // Draw a half‑ellipse (0° to 180°)
                        graphics.DrawArc(arcPen, arcBounds, 0f, 180f);
                    }

                    // ----- Fill a shape (ellipse) -----
                    using (Brush fillBrush = new SolidBrush(Color.FromArgb(128, 173, 216, 230))) // semi‑transparent light blue
                    {
                        RectangleF fillBounds = new RectangleF(-80, -40, 160, 80);
                        graphics.FillEllipse(fillBrush, fillBounds);
                    }

                    // (Optional) Reset transformations if more drawing follows
                    // graphics.ResetTransform();
                }

                // Save the resulting image as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
