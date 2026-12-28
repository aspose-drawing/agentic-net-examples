using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

        // Desired DPI (dots per inch) for the bitmap – this determines how many pixels represent an inch
        const float dpi = 96f;

        // Size of the bitmap in inches
        const float widthInches = 4f;
        const float heightInches = 3f;

        // Convert inches to pixels for bitmap creation
        int widthPixels = (int)Math.Ceiling(widthInches * dpi);
        int heightPixels = (int)Math.Ceiling(heightInches * dpi);

        try
        {
            // Create a bitmap with the calculated pixel dimensions and a 32‑bpp ARGB pixel format
            using (var bitmap = new Bitmap(widthPixels, heightPixels, PixelFormat.Format32bppArgb))
            {
                // Set the bitmap resolution so that the graphics object can translate inches correctly
                bitmap.SetResolution(dpi, dpi);

                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Use inches as the unit for all subsequent drawing calls
                    graphics.PageUnit = GraphicsUnit.Inch;

                    // Define a rectangle in inches (positioned at 0.5", 0.5" with size 2" x 1")
                    var rect = new RectangleF(0.5f, 0.5f, 2.0f, 1.0f);

                    // Pen width is also expressed in inches because PageUnit is set to Inch
                    using (var pen = new Pen(Color.Blue, 0.02f)) // 0.02 inch line width
                    using (var brush = new SolidBrush(Color.FromArgb(128, Color.Red))) // semi‑transparent red
                    {
                        // Fill and then outline the rectangle
                        graphics.FillRectangle(brush, rect);
                        graphics.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
                    }
                }

                // Save the bitmap as a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors – do not swallow exceptions
            Console.Error.WriteLine("An error occurred while creating or saving the image:");
            Console.Error.WriteLine(ex);
        }
    }
}
