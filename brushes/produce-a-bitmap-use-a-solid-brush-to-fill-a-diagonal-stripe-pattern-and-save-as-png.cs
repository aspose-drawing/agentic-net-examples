using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        const int width = 300;
        const int height = 300;
        const int stripeWidth = 20;
        const string outputPath = "diagonal_stripes.png";

        try
        {
            // Create a new bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    // Fill background with white
                    graphics.Clear(Color.White);

                    // Brush for the diagonal stripes
                    using (var stripeBrush = new SolidBrush(Color.FromArgb(255, 30, 144, 255))) // DodgerBlue
                    {
                        // Draw a series of parallelograms that form the stripes
                        for (int offset = -height; offset < width; offset += stripeWidth * 2)
                        {
                            PointF[] points = new PointF[4];
                            points[0] = new PointF(offset, 0);
                            points[1] = new PointF(offset + stripeWidth, 0);
                            points[2] = new PointF(offset + stripeWidth + height, height);
                            points[3] = new PointF(offset + height, height);

                            graphics.FillPolygon(stripeBrush, points);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and has content
            if (File.Exists(outputPath))
            {
                var fileInfo = new FileInfo(outputPath);
                if (fileInfo.Length > 0)
                {
                    Console.WriteLine($"Image successfully saved to '{outputPath}'. Size: {fileInfo.Length} bytes.");
                }
                else
                {
                    Console.Error.WriteLine($"Error: File '{outputPath}' was created but is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Error: File '{outputPath}' was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report any exceptions
            Console.Error.WriteLine($"An exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
