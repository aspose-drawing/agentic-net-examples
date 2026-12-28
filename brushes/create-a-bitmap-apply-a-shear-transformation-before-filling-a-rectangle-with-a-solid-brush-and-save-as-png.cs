using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;

        // Create a bitmap that will hold the drawing.
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a Graphics object for drawing.
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Clear the background to white.
                graphics.Clear(Color.White);

                // Apply a horizontal shear transformation.
                using (var shearMatrix = new Matrix())
                {
                    shearMatrix.Shear(0.5f, 0f);
                    graphics.Transform = shearMatrix;

                    // Fill a rectangle with a solid brush after the shear is applied.
                    using (var brush = new SolidBrush(Color.Blue))
                    {
                        var rect = new Rectangle(20, 20, 100, 60);
                        graphics.FillRectangle(brush, rect);
                    }
                }

                // Determine an output path relative to the current directory.
                string outputPath = Path.Combine(Environment.CurrentDirectory, "sheared_rectangle.png");

                // Save the bitmap as a PNG file.
                bitmap.Save(outputPath, ImageFormat.Png);

                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
    }
}
