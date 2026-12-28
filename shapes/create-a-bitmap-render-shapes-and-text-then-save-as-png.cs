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
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.png");

        // Create a bitmap of desired size
        using (Bitmap bitmap = new Bitmap(400, 300))
        {
            // Obtain a Graphics object for drawing
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // High‑quality rendering
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.White);

                // Draw a filled rectangle
                using (SolidBrush rectBrush = new SolidBrush(Color.LightBlue))
                using (Pen rectPen = new Pen(Color.DarkBlue, 2))
                {
                    Rectangle rect = new Rectangle(50, 50, 150, 100);
                    graphics.FillRectangle(rectBrush, rect);
                    graphics.DrawRectangle(rectPen, rect);
                }

                // Draw an ellipse with a gradient fill
                using (LinearGradientBrush ellipseBrush = new LinearGradientBrush(
                           new Rectangle(250, 50, 100, 100),
                           Color.LightCoral,
                           Color.DarkRed,
                           LinearGradientMode.ForwardDiagonal))
                using (Pen ellipsePen = new Pen(Color.Maroon, 2))
                {
                    graphics.FillEllipse(ellipseBrush, 250, 50, 100, 100);
                    graphics.DrawEllipse(ellipsePen, 250, 50, 100, 100);
                }

                // Draw a diagonal line
                using (Pen linePen = new Pen(Color.Green, 3))
                {
                    graphics.DrawLine(linePen, 0, 0, bitmap.Width, bitmap.Height);
                }

                // Draw a polygon (triangle)
                using (SolidBrush polyBrush = new SolidBrush(Color.FromArgb(128, Color.Yellow)))
                using (Pen polyPen = new Pen(Color.Orange, 2))
                {
                    Point[] points = {
                        new Point(200, 200),
                        new Point(300, 200),
                        new Point(250, 120)
                    };
                    graphics.FillPolygon(polyBrush, points);
                    graphics.DrawPolygon(polyPen, points);
                }

                // Draw some text
                using (Font font = new Font("Arial", 24, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(Color.Black))
                {
                    string text = "Aspose.Drawing Demo";
                    // Measure the text to center it
                    SizeF textSize = graphics.MeasureString(text, font);
                    PointF textPos = new PointF(
                        (bitmap.Width - textSize.Width) / 2,
                        bitmap.Height - textSize.Height - 20);
                    graphics.DrawString(text, font, textBrush, textPos);
                }
            }

            // Save the bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Image successfully saved to: {outputPath}");
    }
}
