using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "scaled_rectangles.png");

        try
        {
            // Create a bitmap of 200x200 pixels
            using (Bitmap bitmap = new Bitmap(200, 200))
            {
                // Obtain a Graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Apply coordinate scaling: 2x horizontally, 1.5x vertically
                    graphics.ScaleTransform(2.0f, 1.5f);

                    // First rectangle (red)
                    Rectangle rect1 = new Rectangle(10, 10, 60, 40);
                    using (SolidBrush brush1 = new SolidBrush(Color.FromArgb(200, 255, 0, 0))) // semi‑transparent red
                    {
                        graphics.FillRectangle(brush1, rect1);
                    }

                    // Second rectangle (green) overlapping the first
                    Rectangle rect2 = new Rectangle(30, 20, 80, 50);
                    using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(150, 0, 255, 0))) // semi‑transparent green
                    {
                        graphics.FillRectangle(brush2, rect2);
                    }

                    // Third rectangle (blue) overlapping both
                    Rectangle rect3 = new Rectangle(50, 5, 70, 70);
                    using (SolidBrush brush3 = new SolidBrush(Color.FromArgb(120, 0, 0, 255))) // semi‑transparent blue
                    {
                        graphics.FillRectangle(brush3, rect3);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating or saving the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
