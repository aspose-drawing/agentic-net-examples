using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        const int imageWidth = 400;
        const int imageHeight = 400;
        const int ellipseCount = 10;
        const float penWidth = 2f;
        const string outputFileName = "concentric_ellipses.png";

        try
        {
            // Determine output file path (current directory)
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);

            // Create a blank bitmap and draw on it
            using (var bitmap = new Bitmap(imageWidth, imageHeight))
            using (var graphics = Graphics.FromImage(bitmap))
            using (var pen = new Pen(Color.Blue) { Width = penWidth })
            {
                // Fill background with white
                graphics.Clear(Color.White);

                // Calculate step size for each concentric ellipse
                float stepX = (float)imageWidth / (ellipseCount * 2);
                float stepY = (float)imageHeight / (ellipseCount * 2);

                // Draw ellipses from outermost to innermost
                for (int i = 0; i < ellipseCount; i++)
                {
                    float insetX = i * stepX;
                    float insetY = i * stepY;
                    float rectWidth = imageWidth - 2 * insetX;
                    float rectHeight = imageHeight - 2 * insetY;

                    var rect = new RectangleF(insetX, insetY, rectWidth, rectHeight);
                    graphics.DrawEllipse(pen, rect);
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
            return 0; // success
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1; // indicate failure
        }
    }
}
