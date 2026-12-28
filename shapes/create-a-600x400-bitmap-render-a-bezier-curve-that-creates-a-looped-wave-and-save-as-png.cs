using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const int width = 600;
        const int height = 400;
        string outputFile = Path.Combine(Environment.CurrentDirectory, "looped_wave.png");

        try
        {
            // Create a bitmap with the desired dimensions
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Define a blue pen with a reasonable thickness
                    using (Pen pen = new Pen(Color.Blue, 3))
                    {
                        // Define points for a looped Bezier wave
                        PointF p1 = new PointF(50, 200);
                        PointF p2 = new PointF(150, 50);
                        PointF p3 = new PointF(250, 350);
                        PointF p4 = new PointF(350, 200);

                        // Draw the first half of the loop
                        graphics.DrawBezier(pen, p1, p2, p3, p4);

                        // Mirror the curve to complete the loop
                        PointF p5 = new PointF(450, 50);
                        PointF p6 = new PointF(550, 350);
                        PointF p7 = new PointF(550, 200);

                        graphics.DrawBezier(pen, p4, p5, p6, p7);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created
            if (File.Exists(outputFile))
            {
                Console.WriteLine($"Image successfully saved to: {outputFile}");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the PNG file.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
