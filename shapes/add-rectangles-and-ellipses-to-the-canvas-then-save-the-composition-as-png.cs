using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const int canvasWidth = 400;
        const int canvasHeight = 300;
        const string outputFile = "canvas.png";

        try
        {
            // Create a blank bitmap that will serve as the drawing surface.
            using (var bitmap = new Bitmap(canvasWidth, canvasHeight))
            {
                // Obtain a Graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear the canvas with a white background.
                    graphics.Clear(Color.White);

                    // Define shapes.
                    var rectangleBounds = new Rectangle(50, 50, 200, 100);
                    var ellipseBounds = new Rectangle(150, 120, 180, 120);

                    // Use a disposable Pen cloned from the static Pens.Blue.
                    using (var pen = (Pen)Pens.Blue.Clone())
                    {
                        // Draw rectangle outline.
                        graphics.DrawRectangle(pen, rectangleBounds);
                        // Draw ellipse outline.
                        graphics.DrawEllipse(pen, ellipseBounds);
                    }

                    // Fill the rectangle with a semi‑transparent blue brush.
                    using (var rectBrush = new SolidBrush(Color.FromArgb(128, 0, 0, 255)))
                    {
                        graphics.FillRectangle(rectBrush, rectangleBounds);
                    }

                    // Fill the ellipse with a semi‑transparent red brush.
                    using (var ellipseBrush = new SolidBrush(Color.FromArgb(64, 255, 0, 0)))
                    {
                        graphics.FillEllipse(ellipseBrush, ellipseBounds);
                    }
                }

                // Save the composed image as PNG.
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to \"{outputFile}\".");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them.
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
