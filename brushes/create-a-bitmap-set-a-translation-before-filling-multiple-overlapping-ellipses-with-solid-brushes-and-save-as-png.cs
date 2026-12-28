using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int canvasWidth = 400;
        const int canvasHeight = 300;
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "translated_ellipses.png");

        try
        {
            // Create a blank bitmap to draw on
            using (var bitmap = new Bitmap(canvasWidth, canvasHeight))
            {
                // Obtain a Graphics object for the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with white
                    graphics.Clear(Color.White);

                    // Apply a translation transform (shift drawing origin)
                    graphics.TranslateTransform(50f, 30f);

                    // Define overlapping ellipses with semi‑transparent solid brushes
                    var ellipses = new (RectangleF rect, Color color)[]
                    {
                        (new RectangleF(0, 0, 200, 150), Color.FromArgb(128, Color.Red)),
                        (new RectangleF(50, 30, 200, 150), Color.FromArgb(128, Color.Green)),
                        (new RectangleF(100, 60, 200, 150), Color.FromArgb(128, Color.Blue))
                    };

                    foreach (var (rect, color) in ellipses)
                    {
                        using (var brush = new SolidBrush(color))
                        {
                            graphics.FillEllipse(brush, rect);
                        }
                    }
                }

                // Save the resulting image as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }
}
