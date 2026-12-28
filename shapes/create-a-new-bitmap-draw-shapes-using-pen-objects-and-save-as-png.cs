using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 300;
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "shapes.png");

        try
        {
            // Create a new bitmap to draw on
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background with white color
                    graphics.Clear(Color.White);

                    // Draw a blue diagonal line
                    using (Pen bluePen = new Pen(Color.Blue, 3))
                    {
                        graphics.DrawLine(bluePen, 10, 10, width - 10, height - 10);
                    }

                    // Draw a red rectangle
                    using (Pen redPen = new Pen(Color.Red, 2))
                    {
                        Rectangle rect = new Rectangle(50, 50, 150, 100);
                        graphics.DrawRectangle(redPen, rect);
                    }

                    // Draw a green ellipse inside the rectangle
                    using (Pen greenPen = new Pen(Color.Green, 2))
                    {
                        Rectangle ellipseRect = new Rectangle(50, 50, 150, 100);
                        graphics.DrawEllipse(greenPen, ellipseRect);
                    }

                    // Draw a purple arc
                    using (Pen purplePen = new Pen(Color.Purple, 4))
                    {
                        Rectangle arcRect = new Rectangle(220, 50, 150, 150);
                        graphics.DrawArc(purplePen, arcRect, 0, 270);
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
                Console.Error.WriteLine("Failed to create the output PNG file.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report any errors and exit with error code
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
