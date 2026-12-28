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
        string outputFile = Path.Combine(Environment.CurrentDirectory, "arc_demo.png");

        try
        {
            // Create a blank bitmap and obtain a graphics object
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background and enable antialiasing
                graphics.Clear(Color.White);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Define the bounding rectangle for the arcs
                var arcRect = new Rectangle(50, 50, width - 100, height - 100);

                // Draw first arc (blue)
                graphics.DrawArc(Pens.Blue, arcRect, 0f, 180f);

                // Rotate coordinate system and draw second arc (red)
                graphics.RotateTransform(45f);
                graphics.DrawArc(Pens.Red, arcRect, 0f, 180f);

                // Save the image as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            throw;
        }
    }
}
