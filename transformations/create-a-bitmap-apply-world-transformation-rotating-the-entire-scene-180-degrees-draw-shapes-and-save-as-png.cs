using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 300;
        const string outputFileName = "rotated.png";

        // Create a bitmap that will serve as the drawing surface.
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a Graphics object from the bitmap.
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Optional: improve rendering quality.
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                // Fill the background.
                graphics.Clear(Color.White);

                // Rotate the entire scene 180 degrees around the bitmap centre.
                // To rotate about the centre we translate to the centre, rotate,
                // then translate back.
                graphics.TranslateTransform(width / 2f, height / 2f);
                graphics.RotateTransform(180);
                graphics.TranslateTransform(-width / 2f, -height / 2f);

                // Draw a blue rectangle.
                using (var rectPen = new Pen(Color.Blue, 3))
                {
                    graphics.DrawRectangle(rectPen, 50, 50, 100, 80);
                }

                // Draw a semi‑transparent red ellipse.
                using (var ellipseBrush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                {
                    graphics.FillEllipse(ellipseBrush, 200, 100, 120, 80);
                }

                // Draw a green diagonal line.
                using (var linePen = new Pen(Color.Green, 2))
                {
                    graphics.DrawLine(linePen, 0, 0, width, height);
                }
            }

            // Save the bitmap as a PNG file.
            bitmap.Save(outputFileName, ImageFormat.Png);
        }

        // Verify that the file was created and report its full path.
        string fullPath = Path.GetFullPath(outputFileName);
        if (File.Exists(fullPath))
        {
            Console.WriteLine($"Image successfully saved to: {fullPath}");
        }
        else
        {
            // Let the failure be visible; do not swallow the error.
            throw new FileNotFoundException("Failed to create the output PNG file.", fullPath);
        }
    }
}
