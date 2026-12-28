using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int canvasWidth = 400;
        const int canvasHeight = 300;
        const int ellipseRadiusX = 120;
        const int ellipseRadiusY = 80;
        const int rectWidth = 200;
        const int rectHeight = 100;

        // Output file path (relative to the executable folder)
        string outputPath = "centered_shapes.png";

        try
        {
            // Create a bitmap that will serve as the drawing surface
            using (Bitmap bitmap = new Bitmap(canvasWidth, canvasHeight))
            {
                // Obtain a Graphics object from the bitmap
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    // Clear background
                    g.Clear(Color.White);

                    // Enable high‑quality rendering
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                    // Translate the origin to the centre of the canvas
                    g.TranslateTransform(canvasWidth / 2f, canvasHeight / 2f);

                    // Draw an ellipse centered at the new origin
                    using (Pen ellipsePen = new Pen(Color.Blue, 3))
                    {
                        // Rectangle defining the ellipse bounds (centered at 0,0)
                        RectangleF ellipseBounds = new RectangleF(
                            -ellipseRadiusX,
                            -ellipseRadiusY,
                            ellipseRadiusX * 2,
                            ellipseRadiusY * 2);
                        g.DrawEllipse(ellipsePen, ellipseBounds);
                    }

                    // Draw a rectangle centered at the new origin
                    using (Pen rectPen = new Pen(Color.Red, 3))
                    {
                        RectangleF rectBounds = new RectangleF(
                            -rectWidth / 2f,
                            -rectHeight / 2f,
                            rectWidth,
                            rectHeight);
                        g.DrawRectangle(rectPen, Rectangle.Round(rectBounds));
                    }

                    // Optional: add a label to verify the translation
                    using (Font font = new Font("Arial", 12, FontStyle.Bold))
                    using (Brush textBrush = new SolidBrush(Color.Black))
                    {
                        g.DrawString("Center", font, textBrush, new PointF(-30, -10));
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
