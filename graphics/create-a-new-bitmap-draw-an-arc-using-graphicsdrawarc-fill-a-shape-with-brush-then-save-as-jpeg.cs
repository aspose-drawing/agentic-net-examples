using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static int Main()
    {
        // Define output file path relative to the current directory
        string outputFile = Path.Combine(Environment.CurrentDirectory, "arc_filled.jpg");

        try
        {
            // Create a new bitmap (400x300) with 24‑bit RGB pixel format
            using (Bitmap bitmap = new Bitmap(400, 300, PixelFormat.Format24bppRgb))
            {
                // Obtain a Graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: improve rendering quality
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Define a rectangle that will serve as the base shape
                    Rectangle baseRect = new Rectangle(50, 50, 300, 200);

                    // Fill the rectangle with a solid light‑blue brush
                    using (SolidBrush fillBrush = new SolidBrush(Color.LightBlue))
                    {
                        graphics.FillRectangle(fillBrush, baseRect);
                    }

                    // Draw an arc over the same rectangle using a red pen
                    using (Pen arcPen = new Pen(Color.Red, 3))
                    {
                        // DrawArc expects a RectangleF, start angle, and sweep angle
                        graphics.DrawArc(
                            arcPen,
                            new RectangleF(baseRect.X, baseRect.Y, baseRect.Width, baseRect.Height),
                            0f,
                            180f);
                    }
                }

                // Save the bitmap as a JPEG file
                bitmap.Save(outputFile, ImageFormat.Jpeg);
            }

            Console.WriteLine($"Image successfully created and saved to: {outputFile}");
            return 0;
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
