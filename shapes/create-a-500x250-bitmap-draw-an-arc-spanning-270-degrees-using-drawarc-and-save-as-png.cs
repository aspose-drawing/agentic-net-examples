using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static int Main()
    {
        const int width = 500;
        const int height = 250;
        const float startAngle = 0f;
        const float sweepAngle = 270f;

        // Determine output path relative to the current directory
        string outputFile = Path.Combine(Environment.CurrentDirectory, "arc.png");

        try
        {
            // Create a bitmap with the desired dimensions
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white for better visibility
                    graphics.Clear(Color.White);

                    // Draw the arc using a blue pen
                    // RectangleF defines the bounding ellipse of the arc
                    RectangleF rect = new RectangleF(0, 0, width, height);
                    graphics.DrawArc(Pens.Blue, rect, startAngle, sweepAngle);
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Arc image successfully saved to: {outputFile}");
            return 0;
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the arc image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
