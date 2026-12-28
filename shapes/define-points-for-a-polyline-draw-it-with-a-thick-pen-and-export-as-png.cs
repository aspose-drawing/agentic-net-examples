using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int canvasWidth = 400;
        const int canvasHeight = 300;
        const string outputFile = "polyline.png";

        // Define the points of the polyline
        PointF[] polylinePoints = new PointF[]
        {
            new PointF(50, 250),
            new PointF(100, 50),
            new PointF(200, 150),
            new PointF(300, 80),
            new PointF(350, 250)
        };

        try
        {
            // Create a bitmap to draw on
            using (Bitmap bitmap = new Bitmap(canvasWidth, canvasHeight))
            {
                // Obtain a graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background
                    graphics.Clear(Color.White);

                    // Create a thick blue pen
                    using (Pen thickBluePen = new Pen(Color.Blue, 5f))
                    {
                        // Draw the polyline
                        graphics.DrawLines(thickBluePen, polylinePoints);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Polyline image successfully saved to '{outputFile}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the polyline image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
