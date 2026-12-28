using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file name (relative to the current working directory)
        string outputFileName = Path.Combine(Directory.GetCurrentDirectory(), "arc.png");

        // Create a bitmap of the required size
        using (Bitmap bitmap = new Bitmap(500, 250))
        {
            // Obtain a Graphics object for drawing
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Clear background to white
                graphics.Clear(Color.White);

                // Define the rectangle that bounds the ellipse from which the arc will be taken
                RectangleF arcBounds = new RectangleF(25f, 25f, 450f, 200f);

                // Define start angle and sweep angle (45 degrees)
                float startAngle = 0f;   // degrees clockwise from the x‑axis
                float sweepAngle = 45f;  // degrees clockwise

                // Draw the arc using a blue pen
                using (Pen pen = new Pen(Color.Blue))
                {
                    graphics.DrawArc(pen, arcBounds, startAngle, sweepAngle);
                }
            }

            // Save the bitmap as PNG
            try
            {
                bitmap.Save(outputFileName, ImageFormat.Png);
                Console.WriteLine($"Arc image successfully saved to: {outputFileName}");
            }
            catch (Exception ex)
            {
                // Report any error that occurs during saving
                Console.Error.WriteLine($"Failed to save the image: {ex.Message}");
                throw;
            }
        }
    }
}
