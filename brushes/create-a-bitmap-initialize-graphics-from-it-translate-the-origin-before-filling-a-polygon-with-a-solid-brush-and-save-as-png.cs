using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 300;
        const int height = 200;
        const int translateX = 50;
        const int translateY = 30;
        string outputFile = Path.Combine(Environment.CurrentDirectory, "translated_polygon.png");

        try
        {
            // Create a bitmap that will hold the drawing.
            using (Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Obtain a Graphics object from the bitmap.
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white.
                    graphics.Clear(Color.White);

                    // Translate the origin so that subsequent drawing commands are offset.
                    graphics.TranslateTransform(translateX, translateY);

                    // Define a simple triangle polygon (coordinates are relative to the translated origin).
                    PointF[] polygonPoints = new PointF[]
                    {
                        new PointF(0, 0),
                        new PointF(100, 0),
                        new PointF(50, 80)
                    };

                    // Create a solid brush for filling the polygon.
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(255, 30, 144, 255))) // DodgerBlue
                    {
                        // Fill the polygon.
                        graphics.FillPolygon(brush, polygonPoints);
                    }

                    // Save the bitmap as a PNG file.
                    bitmap.Save(outputFile, ImageFormat.Png);
                }
            }

            // Verify that the file was created and has content.
            if (File.Exists(outputFile))
            {
                long fileSize = new FileInfo(outputFile).Length;
                if (fileSize > 0)
                {
                    Console.WriteLine($"Image successfully saved to '{outputFile}' ({fileSize} bytes).");
                }
                else
                {
                    Console.Error.WriteLine($"Image file was created but appears empty: '{outputFile}'.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Failed to create image file at '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors.
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
