using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        const int width = 200;
        const int height = 200;
        const string outputFile = "rectangle.png";

        try
        {
            // Create a bitmap with a white background
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            using (var pen = new Pen(Color.Blue, 3))
            {
                // Clear the canvas
                graphics.Clear(Color.White);

                // Define rectangle corners
                var topLeft = new Point(20, 20);
                var topRight = new Point(width - 20, 20);
                var bottomRight = new Point(width - 20, height - 20);
                var bottomLeft = new Point(20, height - 20);

                // Draw rectangle using connected line segments
                graphics.DrawLine(pen, topLeft, topRight);
                graphics.DrawLine(pen, topRight, bottomRight);
                graphics.DrawLine(pen, bottomRight, bottomLeft);
                graphics.DrawLine(pen, bottomLeft, topLeft);

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Rectangle image saved successfully to '{outputFile}'.");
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
