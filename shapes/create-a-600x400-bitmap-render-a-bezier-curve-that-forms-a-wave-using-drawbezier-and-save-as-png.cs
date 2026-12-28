using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        const int width = 600;
        const int height = 400;
        const string outputFile = "wave.png";

        try
        {
            // Create bitmap and obtain graphics object
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            using (var pen = new Pen(Color.Blue, 2))
            {
                // Fill background
                graphics.Clear(Color.White);

                // Define wave-like Bézier points
                var start = new PointF(0, height / 2f);
                var ctrl1 = new PointF(width * 0.25f, 0);
                var ctrl2 = new PointF(width * 0.75f, height);
                var end = new PointF(width, height / 2f);

                // Draw the curve
                graphics.DrawBezier(pen, start, ctrl1, ctrl2, end);

                // Save as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to '{outputFile}'.");
            return 0; // success
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1; // failure
        }
    }
}
