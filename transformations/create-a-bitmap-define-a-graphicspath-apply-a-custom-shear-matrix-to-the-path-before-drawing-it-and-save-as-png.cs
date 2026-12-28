using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        try
        {
            const int width = 200;
            const int height = 200;
            string outputFile = Path.Combine(Environment.CurrentDirectory, "sheared.png");

            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background
                    graphics.Clear(Color.White);

                    // Define a simple rectangle path
                    using (var path = new GraphicsPath())
                    {
                        path.AddRectangle(new Rectangle(50, 50, 100, 100));

                        // Create a shear matrix (horizontal shear)
                        using (var shear = new Matrix())
                        {
                            shear.Shear(0.5f, 0f); // shearX = 0.5, shearY = 0
                            path.Transform(shear);
                        }

                        // Draw the transformed path
                        using (var pen = new Pen(Color.Blue, 2))
                        {
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the result as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image saved successfully to: {outputFile}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
