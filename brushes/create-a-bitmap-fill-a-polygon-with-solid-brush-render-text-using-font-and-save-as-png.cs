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
        try
        {
            // Define output file path (relative to the current directory)
            string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

            // Create a bitmap and obtain a graphics object from it
            using (var bitmap = new Bitmap(400, 300))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Clear background with a light gray color
                graphics.Clear(Color.FromArgb(255, 240, 240, 240));

                // Define a polygon (a simple five‑point star)
                Point[] polygonPoints = new Point[]
                {
                    new Point(200, 50),
                    new Point(240, 150),
                    new Point(350, 150),
                    new Point(260, 210),
                    new Point(300, 320),
                    new Point(200, 250),
                    new Point(100, 320),
                    new Point(140, 210),
                    new Point(50, 150),
                    new Point(160, 150)
                };

                // Fill the polygon with a solid blue brush
                using (var fillBrush = new SolidBrush(Color.FromArgb(255, 30, 144, 255))) // DodgerBlue
                {
                    graphics.FillPolygon(fillBrush, polygonPoints);
                }

                // Draw the polygon outline with a black pen
                using (var outlinePen = new Pen(Color.Black, 2))
                {
                    graphics.DrawPolygon(outlinePen, polygonPoints);
                }

                // Prepare a font and brush for the text
                using (var font = new Font("Arial", 24, FontStyle.Bold))
                using (var textBrush = new SolidBrush(Color.White))
                {
                    string text = "Hello Aspose.Drawing!";
                    // Measure the text size to center it
                    SizeF textSize = graphics.MeasureString(text, font);
                    PointF textLocation = new PointF(
                        (bitmap.Width - textSize.Width) / 2,
                        (bitmap.Height - textSize.Height) / 2);

                    graphics.DrawString(text, font, textBrush, textLocation);
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
        }
    }
}
