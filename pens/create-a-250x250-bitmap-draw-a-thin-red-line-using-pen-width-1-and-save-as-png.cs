using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

class Program
{
    static int Main()
    {
        // Define output file path relative to the current directory
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        try
        {
            // Create a 250x250 bitmap
            using (Bitmap bitmap = new Bitmap(250, 250))
            {
                // Obtain a graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white for visibility
                    graphics.Clear(Color.White);

                    // Create a thin red pen (width = 1)
                    using (Pen redPen = new Pen(Color.Red, 1))
                    {
                        // Draw a line from the top‑left to the bottom‑right corner
                        graphics.DrawLine(redPen, 0, 0, bitmap.Width - 1, bitmap.Height - 1);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputFile}");
            return 0; // success
        }
        catch (Exception ex)
        {
            // Report any error; do not swallow exceptions
            Console.Error.WriteLine("An error occurred while creating or saving the image:");
            Console.Error.WriteLine(ex);
            return 1; // indicate failure
        }
    }
}
