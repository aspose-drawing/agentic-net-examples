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
        string outputFile = Path.Combine(Environment.CurrentDirectory, "translated_arcs.png");

        try
        {
            // Create a blank bitmap with a white background
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background
                    graphics.Clear(Color.White);

                    // Enable high‑quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Translate the origin to the centre of the image
                    graphics.TranslateTransform(width / 2f, height / 2f);

                    // Prepare a pen for drawing arcs
                    using (Pen pen = new Pen(Color.Blue, 3))
                    {
                        // First arc (radius 80)
                        RectangleF rect1 = new RectangleF(-80, -80, 160, 160);
                        graphics.DrawArc(pen, rect1, 0, 120);

                        // Second arc (radius 120, shifted by additional translation)
                        graphics.TranslateTransform(30, 20); // additional local translation
                        RectangleF rect2 = new RectangleF(-120, -120, 240, 240);
                        graphics.DrawArc(pen, rect2, 150, 180);

                        // Reset to original translation before drawing the third arc
                        graphics.TranslateTransform(-30, -20);
                        RectangleF rect3 = new RectangleF(-60, -60, 120, 120);
                        graphics.DrawArc(pen, rect3, 270, 90);
                    }
                }

                // Save the result as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
